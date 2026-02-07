<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="balance_confirmation_List.aspx.cs" Inherits="BalanceConfirmation_Control_balance_confirmation_List" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script type="text/javascript">
        var TotalChkBx;
        var Counter;
        window.onload = function () {
            //Get total no. of CheckBoxes in side the GridView.
            TotalChkBx = parseInt('<%= this.gv_list.Rows.Count %>');
            //Get total no. of checked CheckBoxes in side the GridView.
            Counter = 0;
        }

        function HeaderClick(CheckBox) {
            //Get target base & child control.
            var TargetBaseControl = document.getElementById('<%= this.gv_list.ClientID %>');
            var TargetChildControl = "selectchk";

            //Get all the control of the type INPUT in the base control.
            var Inputs = TargetBaseControl.getElementsByTagName("input");

            //Checked/Unchecked all the checkBoxes in side the GridView.
            for (var n = 0; n < Inputs.length; ++n)
                if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0)
                    Inputs[n].checked = CheckBox.checked;
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function ChildClick(CheckBox, HCheckBox) {
            //get target base & child control.
            var HeaderCheckBox = document.getElementById(HCheckBox);

            //Modifiy Counter;            
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;

            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }

        //
        $(document).ready(function () {
            $('.date').datepicker({
                changeMonth: true,
                changeYear: true,
            });
        });

        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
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
            <div class="title-grid">
                VENDOR BALANCE CONFIRMATION REPORT
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />

                </div>
                <h2 data-id="basic-info" class="accordian-heading">Upload Vendor Balance Confirmation File</h2>
                <div class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr width="100%">
                            <td colspan="2" valign="top">
                                <span class="download"><a id="href_download" runat="server">Download Vendor Balance Confirmation Sample Excel</a>
                            </td>
                            <td valign="top"></td>
                            <td><a href="Dashboard.aspx" class="button" style="float: right">Back</a></td>
                        </tr>
                        <tr width="100%">
                            <td width="15%" valign="top">
                                <strong>Upload File</strong><span class="star">*</span>
                            </td>
                            <td width="25%" valign="top" align="left">
                                <asp:FileUpload ID="fu_file" runat="server" onchange="FileSizeValidation(this.id)"/>
                                <span style="color: #7a0a0a">Only XLS or XLSX File allowed.</span>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" Display="Dynamic" runat="server" ValidationGroup="Add" ErrorMessage="Please upload file." ControlToValidate="fu_file"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="Dynamic" ErrorMessage="Invalid File!"
                                    ValidationGroup="Add" ValidationExpression="^[^.]+([.]xls|[.]XLS|[.]xlsx|[.]XLSX)$"
                                    ControlToValidate="fu_file"></asp:RegularExpressionValidator>
                            </td>
                            <td width="20%" valign="top">
                                <asp:Button ID="btn_Submit" class="button" runat="server" ValidationGroup="Add" Text="Submit" OnClick="btn_submit_Click" />
                                <asp:HiddenField ID="hfflagXls" runat="server" />
                            </td>
                            <td width="40%" valign="top"></td>
                        </tr>
                    </table>
                    <div>

                        <asp:Label ID="lbl_SuccessCount" runat="server" Font-Bold="True" ForeColor="Green" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_not_insert_Count" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Successmsg" runat="server" Font-Bold="True" ForeColor="Green" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_errormsg" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label>
                    </div>

                </div>
                <h2 data-id="basic-info" class="accordian-heading">Vendor Balance Confirmation List</h2>
                <div class="accordian-content">
                    <div>
                        <table width="100%">
                            <tr width="100%" style="display:none">
                                <td width="20%"><strong> As On Date (From) </strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="date" autocomplete="off" Width="200px" onkeyup="validCal(this)"></asp:TextBox></td>
                                <td width="20%"><strong>As On Date (To)</strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="date" autocomplete="off" Width="200px" onkeyup="validCal(this)"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td colspan="4"></td>
                            </tr>
                            <tr>
                                <td><strong>Vendor Code </strong></td>
                                <td>
                                    <asp:TextBox ID="txtSearch" runat="server" autocomplete="off" Width="200px"></asp:TextBox>
                                </td>
                                <td></td>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="खोज / Search" CssClass="button" OnClick="btnSearch_Click" /></td>
                            </tr>

                        </table>
                    </div>
                    <br />
                    <hr />
                    <br />
                    <div id="div_grid" runat="server">
                        <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="true"
                            Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                        &nbsp;
                    <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="true"
                        Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                        &nbsp;
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="true"
                        Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                        &nbsp;
                    <asp:Button ID="btn_enable" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="true"
                        Text="On" OnClick="btn_enable_Click" />
                        &nbsp;
                    <asp:Button ID="btn_disable" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="true"
                        Text="Off" OnClick="btn_disable_Click" />
                        <div style="float: right">
                            <span class="download">
                                <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                        </div>
                        <br />
                        <label>Total No. Balance Confirmation  :</label>
                        <asp:Label ID="lbl_count" runat="server"></asp:Label>
                        <br />
                        <asp:GridView ID="gv_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table" OnRowCreated="gv_list_RowCreated"
                            AutoGenerateColumns="False" PageSize="1000" AlternatingRowStyle-CssClass="odd" OnRowCommand="gv_list_RowCommand" OnRowDataBound="gv_list_RowDataBound">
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
                                <asp:TemplateField HeaderText="#">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" runat="server" onclick="javascript:HeaderClick(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Sr_No" runat="server" Text='<%# Eval("Sr_No")%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor  Code">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Vendor_Code" runat="server" Text='<%# Eval("Vendor_Code")%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="10%" />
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
                                    <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                    <ItemStyle HorizontalAlign="Left" Width="12%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Credit / Debit">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Credit_Debit" runat="server" Text='<%#Eval("Credit_Debit") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                    <ItemStyle HorizontalAlign="Left" Width="12%" />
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
                                    <HeaderStyle HorizontalAlign="Left" Width="4%" />
                                    <ItemStyle HorizontalAlign="Left" Width="4%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Left">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Balance_Id")%>'
                                            CommandName="Modify"> Edit</asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="4%" />
                                    <ItemStyle HorizontalAlign="Left" Width="4%" />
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

