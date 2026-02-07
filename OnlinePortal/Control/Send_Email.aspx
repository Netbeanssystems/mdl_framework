<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Send_Email.aspx.cs" Inherits="OnlinePortal_Control_Send_Email" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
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

            <div class="title-grid">
                User List
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="color:#119861; border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"> </asp:Label>
                    <br />
                    <asp:Label ID="lblError" runat="server" Visible="false" Style="color:#da0a0a;border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="datetails" runat="server">
                    <div>
                        <table border="0" width="100%" style="margin-bottom: 10px">
                            <tr width="100%">
                                <td width="30%">
                                    <asp:TextBox ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee Id and Search..."></asp:TextBox>
                                </td>
                                <td width="30%">
                                    <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                        Text="खोज / Search" OnClick="btn_search_Click" /></td>
                                <td width="40%"></td>
                            </tr>
                        </table>
                    </div>
                    <div>
                        <table border="0" width="100%" style="margin-bottom: 10px">
                            <tr width="100%">
                                <td width="30%">
                                    <asp:DropDownList ID="ddlTemplateType" runat="server" CssClass="width300">
                                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="Template 1"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="Template 2"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfv_ddlTemplateType" ControlToValidate="ddlTemplateType" ValidationGroup="Email" InitialValue="0" runat="server" ErrorMessage="</br>Select Template" Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                                <td width="30%">
                                    <asp:Button ID="btn_SendEmail" runat="server" ValidationGroup="Email" class="button-sub marTop0"
                                        Text="Send Email" OnClick="btn_SendEmail_Click" />
                                </td>
                                <td width="40%"></td>
                            </tr>
                        </table>
                    </div>
                    <div style="margin-bottom: 10px">
                         <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="true"></asp:Label>
                    </div>
                    <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="100"
                        AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_job_details_list_RowCommand"
                        OnRowDataBound="gd_job_details_list_RowDataBound">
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
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                <ItemStyle HorizontalAlign="Center" Width="2%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="क्र. सं. / Sr.No">
                                <ItemTemplate>
                                    <asp:Label ID="lblSr_No" runat="server" Text='<%# Eval("Sr_No")%>'></asp:Label>
                                    <asp:Label ID="lblreg_Id" runat="server" Text='<%# Eval("reg_Id")%>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                <ItemStyle HorizontalAlign="Center" Width="2%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Employee ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblEmployee_Id" runat="server" Text='<%#Eval("Employee_Id")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                <ItemStyle HorizontalAlign="Left" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Pension ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblPensionID" runat="server" Text='<%#Eval("PensionID")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                <ItemStyle HorizontalAlign="Left" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Name">
                                <ItemTemplate>
                                  <asp:Label ID="lblFullName" runat="server" Text='<%#Eval("Full_Name")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="20%" />
                                <ItemStyle HorizontalAlign="Left" Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Email ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblEmailID" runat="server" Text='<%#Eval("primary_email")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="15%" />
                                <ItemStyle HorizontalAlign="Left" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mobile No">
                                <ItemTemplate>
                                    <asp:Label ID="lblMobileNo" runat="server" Text='<%#Eval("mobile_no")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Date Of Retirement">
                                <ItemTemplate>
                                    <asp:Label ID="lblDateOfRetirement" runat="server" Text='<%#Eval("DateOfRetirement")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="स्थिति / Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>' Style="cursor: none;"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="5%" />
                                <ItemStyle HorizontalAlign="Left" Width="5%" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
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
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_search" />
            <asp:PostBackTrigger ControlID="btn_SendEmail" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
