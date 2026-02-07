<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="OPD_Claims.aspx.cs" Inherits="OnlinePortal_Control_OPD_Claims" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <script type="text/javascript">
        function pageLoad() {
            $(".clsfo").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                maxDate: '0',
                yearRange: '1940:2050'
            });
        }
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false
        }
    </script>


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
        OPD Claims
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <div align="center">
            <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            <br />
            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
        </div>
        <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
        <div class="accordian-content" id="datetails" runat="server">
            <div>
                <asp:TextBox ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee Id and Search..."></asp:TextBox>
                &nbsp;
                    <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="खोज / Search" OnClick="btn_search_Click" />
            </div>
            <br />
            <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20"
                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_job_details_list_RowCommand"
                OnRowDataBound="gd_job_details_list_RowDataBound">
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
                            <%# Container.DataItemIndex + 1 %>
                            <asp:Label ID="lblOPD_Id" runat="server" Text='<%# Eval("OPD_Id")%>' Visible="false"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="2%" />
                        <ItemStyle HorizontalAlign="Center" Width="2%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Employee Name">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployee_name" runat="server" Text='<%#Eval("Employee_Name")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="12%" />
                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Employee Id">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployee_Id" runat="server" Text='<%#Eval("Employee_Id")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="12%" />
                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Date Of Retirement">
                        <ItemTemplate>
                            <asp:Label ID="lblDate_Of_Retirement" runat="server" Text='<%#Eval("Date_Of_Retirement")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="20%" />
                        <ItemStyle HorizontalAlign="Left" Width="20%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Designation">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployee_Designation" runat="server" Text='<%#Eval("Employee_Designation")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="15%" />
                        <ItemStyle HorizontalAlign="Left" Width="15%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mobile Number">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployee_Mobile_Number" runat="server" Text='<%#Eval("Employee_Mobile_Number")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="View Claim">
                        <ItemTemplate>
                            <%--<asp:LinkButton ID="lbtn_LC" runat="server" CommandArgument='<%# Eval("OPD_Id")%>'
                                CommandName="View">View Claim</asp:LinkButton>--%>
                            <a id="lbtnViewClaim" runat="server" target="_blank">View Claim</a>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Claim Date">
                        <ItemTemplate>
                            <asp:Label ID="lblClaimDate" runat="server" Text='<%#Eval("Added_On")%>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Paid On">
                        <ItemTemplate>
                            <asp:Label ID="lblIsApproved" runat="server" Text='<%#Eval("IsApproved")%>' Visible="false"></asp:Label>
                            <asp:Label ID="lblActionDate" runat="server" Text='<%#Eval("Paid_On")%>' Visible="false"></asp:Label>

                            <asp:TextBox ID="txtPaidOn" onkeypress="return false;" runat="server" CssClass="clsfo" ValidationGroup = '<%# "Group_" + Container.DataItemIndex %>' onkeyup="validCal(this)"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_txtPaidOn" runat="server" ErrorMessage="Please enter paid on date." ValidationGroup = '<%# "Group_" + Container.DataItemIndex %>' ControlToValidate="txtPaidOn"></asp:RequiredFieldValidator>
                            <asp:Button ID="btnPaid" runat="server" OnClick="btn_paid_Click" Text="Paid" ValidationGroup = '<%# "Group_" + Container.DataItemIndex %>'/>
                            <asp:Button ID="btnReject" runat="server" OnClick="btn_Reject_Click" Text="Reject"/>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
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
</asp:Content>