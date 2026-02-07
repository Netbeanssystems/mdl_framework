<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="user_status.aspx.cs" Inherits="OnlinePortal_Control_user_status" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
            <br />
            <br />
            <h2 data-id="basic-info" class="accordian-heading">User Status</h2>
            <div class="accordian-content1">
                <div id="ShowMsg" runat="server" style="color: green"></div>
                <div class="formholder keepmeleft" id="RegForm" runat="server">
                    <table class="tabelwrap">
                        <tr>
                            <td>
                                 <strong>Category </strong>
                            </td>
                            <td>
                                  <strong>User Status</strong>
                            </td>
                            <td> <strong>Employee ID</strong> </td>
                            <td><strong>Date of Retirement</strong> </td>
                        </tr>
                        <tr>
                            <td>
                                 <asp:DropDownList ID="ddl_category" runat="server">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem Value="Y">Executive</asp:ListItem>
                                <asp:ListItem Value="N">Non Executive</asp:ListItem>
                            </asp:DropDownList>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddl_User_Status" runat="server">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem Value="1">Logged in Users</asp:ListItem>
                                <asp:ListItem Value="0">Non-Logged in Users</asp:ListItem>
                            </asp:DropDownList>
                            </td>
                              <td>
                                <asp:TextBox ID="txt_EmployeeID" runat="server" placeholder="Employee ID"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_DateOfRetirement" runat="server" placeholder="Date of Retirement" autocomplete="off"></asp:TextBox>
                            </td>
                            <td>
                                 <asp:Button ID="btn_submit" runat="server" OnClick="btn_submit_Click" CssClass="button-sub marTop0" Text="खोज / Search" Width="150px" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <br />
            <h2 data-id="basic-info" class="accordian-heading">User List</h2>
            <div class="accordian-content1">
                <div align="left">
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server"></asp:Label>
                    <span style="float:right"><asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                </div>
                <br />
                <asp:GridView ID="gv_employee" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd">
                    <EmptyDataTemplate>
                        <asp:Label runat="server" Text="No Records Found"></asp:Label>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField HeaderText="Sr.No.">
                            <ItemTemplate>
                                <asp:Label ID="lbl_sr_no" runat="server" Text='<%# Eval("Sr_No")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="5%" />
                            <ItemStyle HorizontalAlign="Left" Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee Id.">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Employee_Id" runat="server" Text='<%# Eval("Employee_Id")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Name">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Full_Name" runat="server" Text='<%# Eval("Full_Name")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="30%" />
                            <ItemStyle HorizontalAlign="Left" Width="30%" />
                        </asp:TemplateField>
                       <asp:TemplateField HeaderText="Email ID">
                        <ItemTemplate>
                            <asp:Label ID="lblEmailID" runat="server" Text='<%#Eval("primary_email")%>'></asp:Label>
                        </ItemTemplate>
                         <HeaderStyle HorizontalAlign="Left" Width="20%" />
                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Mobile No">
                        <ItemTemplate>
                            <asp:Label ID="lblMobileNo" runat="server" Text='<%#Eval("mobile_no")%>'></asp:Label>
                        </ItemTemplate>
                          <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Date Of Retirement">
                        <ItemTemplate>
                            <asp:Label ID="lblDateOfRetirement" runat="server" Text='<%#Eval("DateOfRetirement")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="15%" />
                        <ItemStyle HorizontalAlign="Left" Width="15%" />
                    </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top" width="60%"></td>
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
    <style>
        .accordian-content1 {
            border: 1px solid #ccc;
            padding: 20px 10px;
            border-top: 0;
            margin-bottom: 1px;
            background: #fff;
        }

        .formholder {
            border: 1px solid #fff;
        }
          .tabelwrap td {
    padding: 0px 40px 5px 0px;
}
    </style>
    <script>
        function pageLoad() {
            var dob = $('#<%=txt_DateOfRetirement.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
        }
    </script>

</asp:Content>


