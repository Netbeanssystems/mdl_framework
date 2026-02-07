<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Event_List.aspx.cs" Inherits="OnlinePortal_Control_Event_List" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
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
        function FileSizeValidation(id) {
            var uploadField = document.getElementById(id);
            var filePath = uploadField.value;
            var fileSize = uploadField.files[0].size
            var allowedExtensions = /(\.xls|\.xlsx)$/i;
            if (!allowedExtensions.exec(filePath)) {
                alert('Please upload file having extensions .xls/.xlsx only.');
                uploadField.value = '';
            }
        }
    </script>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="title-grid">Event List</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                </div>
                <h2 data-id="basic-info" class="accordian-heading">Upload Event</h2>
                <div class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr width="100%">
                            <td width="50%" valign="top">
                                <span class="download"><a id="href_download" runat="server">Download Event Sample Excel</a>
                            </td>
                            <td width="50%" valign="top"></td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                    </table>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr width="100%">
                            <td width="15%" valign="top">
                                <strong>Upload File</strong><span class="star">*</span>
                            </td>
                            <td width="25%" valign="top" align="left">
                                <asp:FileUpload ID="fu_file" runat="server" onchange="FileSizeValidation(this.id)" />
                                <span style="color: #7a0a0a">Only XLS or XLSX File allowed.</span>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ValidationGroup="Add" ErrorMessage="Please upload file." ControlToValidate="fu_file"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="Dynamic" ErrorMessage="Invalid File!"
                                    ValidationGroup="Add" ValidationExpression="^[^.]+([.]xls|[.]XLS|[.]xlsx|[.]XLSX)$"
                                    ControlToValidate="fu_file"></asp:RegularExpressionValidator>
                            </td>
                            <td width="20%" valign="top">
                                <asp:Button ID="btn_Submit" class="button" runat="server" ValidationGroup="Add" Text="Submit" OnClick="btn_submit_Click" /></td>
                            <td width="40%" valign="top"></td>
                        </tr>
                    </table>
                    <div>
                        <asp:HiddenField ID="hfflagXls" runat="server" />
                        <asp:HiddenField ID="hf_VendorId" runat="server" />
                        <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label><br />
                        <asp:Label ID="lbl_dupmsg" runat="server" Font-Bold="True" ForeColor="Blue" Visible="false"></asp:Label><br />
                        <asp:Label ID="lbl_error" runat="server" Font-Bold="True" ForeColor="#FF8000" Visible="false"></asp:Label><br />
                    </div>
                </div>

                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="details" runat="server">
                    <div>
                        <table width="100%" style="margin-bottom:15px">
                            <tr width="100%" style="margin-bottom:15px">
                                <td width="20%"><strong>From Date</strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txtFromDate" runat="server" autocomplete="off" Width="200px" CssClass="date" onkeyup="validCal(this)"></asp:TextBox></td>
                                <td width="20%"><strong>To Date</strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txtToDate" runat="server" autocomplete="off" Width="200px" CssClass="date" onkeyup="validCal(this)"></asp:TextBox></td>
                            </tr>
                            <tr width="100%" style="margin-bottom:15px">
                                <td><strong>Employee ID</strong></td>
                                <td>
                                    <asp:TextBox ID="txt_Employee_Id" runat="server" Width="200px"></asp:TextBox></td>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="खोज / Search" CssClass="button" OnClick="btnSearch_Click" />
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div id="div_grid" runat="server">
                        <asp:Button ID="btn_approve" runat="server" class="button-sub marTop0" CausesValidation="false"
                            Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                        &nbsp;
                <asp:Button ID="btn_block" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                        &nbsp;
                <asp:Button ID="btn_delete" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="मिटाना / Delete" OnClick="btn_delete_Click" />

                        <div style="float: right">
                            <span class="download">
                                <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                        </div>
                        <br />
                        <label>Total No. Event :</label>
                        <asp:Label ID="lbl_count" runat="server"></asp:Label>
                        <br />
                        <asp:GridView ID="gd_trade_list" runat="server" Width="100%" border="1" PageSize="10"
                            CellSpacing="0" CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                            OnRowDataBound="gd_trade_list_RowDataBound" OnRowCommand="gd_trade_list_RowCommand">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="3%" />
                                    <ItemStyle HorizontalAlign="Left" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sr.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("Event_Id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="3%" />
                                    <ItemStyle HorizontalAlign="Left" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Employee Id">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Employee_Id" runat="server" Text='<%#Eval("Employee_Id") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                    <ItemStyle HorizontalAlign="Left" Width="12%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Event Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Event_Date" runat="server" Text='<%#Eval("Event_Date") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                    <ItemStyle HorizontalAlign="Left" Width="10" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Event Time">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Event_Time" runat="server" Text='<%#Eval("Event_Time") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                    <ItemStyle HorizontalAlign="Left" Width="10%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Event Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Event_Name" runat="server" Text='<%#Eval("Event_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="46%" />
                                    <ItemStyle HorizontalAlign="Left" Width="46" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Status" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Event_Id")%>'
                                            CommandName="Modify"> Edit</asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>
                            </Columns>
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
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_Submit" />
        </Triggers>
    </asp:UpdatePanel>

    <script>
        function pageLoad() {
            $('.date').datepicker({
                changeMonth: true,
                changeYear: true,
            });
        }
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false
        }
    </script>
</asp:Content>

