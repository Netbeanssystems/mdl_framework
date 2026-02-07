<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="LeaveBalance_Add.aspx.cs" Inherits="EmployeePortal_Control_LeaveBalance_Add" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script type="text/javascript">
        var message = "";
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
                (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script type="text/javascript">
        function pageLoad() {
            var dob = $('#<%=txtCasual_fromDate.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob1 = $('#<%=txtCasual_todate.ClientID %>');
            $(dob1).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob2 = $('#<%=txthalf_fromdate.ClientID %>');
            $(dob2).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob3 = $('#<%=txthalf_todate.ClientID %>');
            $(dob3).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob4 = $('#<%=txtSick_Fromdate.ClientID %>');
            $(dob4).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob5 = $('#<%=txtSick_todate.ClientID %>');
            $(dob5).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob6 = $('#<%=txtPriv_fromdate.ClientID %>');
            $(dob6).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob7 = $('#<%=txtPriv_todate.ClientID %>');
            $(dob7).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob8 = $('#<%=txtOpt_fromdate.ClientID %>');
            $(dob8).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
            var dob9 = $('#<%=txtOpt_todate.ClientID %>');
            $(dob9).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
        }
        function ValidateInput(obj) {
            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }
        }
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }

    </script>
    <script type="text/javascript">
        function IsNumberWithOneDecimal(txt, evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && !(charCode == 46 || charCode == 8)) {
                return false;
            } else {
                var len = txt.value.length;
                var index = txt.value.indexOf('.');
                if (index > 0 && charCode == 46) {
                    return false;
                }
                if (index > 0) {
                    if ((len + 0) - index > 2) {
                        return false;
                    }
                }

            }
            return true;
        }
    </script>
    <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
    <br />
    <br />

    <div align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <h2 class="accordian-heading">Bulk Upload Leaves</h2>
    <div class="accordian-content1">
        <table width="100%" border="0" cellspacing="0" cellpadding="5">
            <tr width="100%">
                <td width="50%" valign="top">
                    <span class="download"><a id="href_download" runat="server">Download Leave Balance Sample Excel</a>
                </td>
                <td width="50%" valign="top"></td>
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
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" ValidationGroup="Add" ErrorMessage="Please upload file." ControlToValidate="fu_file"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="Dynamic" ErrorMessage="Invalid File!"
                        ValidationGroup="Add" ValidationExpression="^[^.]+([.]xls|[.]XLS|[.]xlsx|[.]XLSX)$"
                        ControlToValidate="fu_file"></asp:RegularExpressionValidator>
                </td>
                <td width="20%" valign="top">
                    <asp:Button ID="btn_bulk_upload" class="button" runat="server" ValidationGroup="Add" Text="Upload" OnClick="btn_bulk_upload_Click" /></td>
                <td width="40%" valign="top"></td>
            </tr>
        </table>
        <div>
            <asp:HiddenField ID="hfflagXls" runat="server" />
            <asp:HiddenField ID="hf_VendorId" runat="server" />
            <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="Green" Visible="false"></asp:Label><br />
            <asp:Label ID="lbl_dupmsg" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label><br />

        </div>
    </div>
    <br />
    <h2 data-id="basic-info" class="accordian-heading">
        <asp:Label ID="lbltitle" runat="server" Text="Leave Balance"></asp:Label>
    </h2>


    <div class="accordian-content1">
        <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div id="div_success" runat="server" visible="false">
                    <strong>
                        <asp:Label ID="lbl_success" runat="server" ForeColor="Maroon"></asp:Label></strong>
                </div>
                <div id="main_div" runat="server">
                    <table>
                        <tr>
                            <td>
                                <h2><strong>Leave Balance : Employee Id - </strong></h2>
                            </td>
                            <td>
                                <asp:TextBox onkeypress="validateKeypressAllNumber();" MaxLength="16" ID="txtEmployeeId" runat="server" placeholder="Employee ID" Style="margin-top: 10px; margin-left: 10px;"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="rfv_employeeId" runat="server" ControlToValidate="txtEmployeeId" ErrorMessage="Please enter Employee ID" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>

                            </td>
                        </tr>
                    </table>
                    <br />
                    <table class="table-list" style="width: 100%">
                        <tr>
                            <th><strong>Leave Type</strong> </th>
                            <th><strong>Deductible From Date</strong> </th>
                            <th><strong>Deductible To Date</strong> </th>
                            <th><strong>Entitlement</strong> </th>
                            <th><strong>Remainder</strong> </th>
                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <asp:Label ID="lblCasual_Leavetype" runat="server" Text="Casual Leave"></asp:Label><span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCasual_fromDate" onkeyup="validCal(this)" runat="server" CssClass="txtWidth"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Deductible From Date" ControlToValidate="txtCasual_fromDate" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtCasual_fromDate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCasual_todate" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Deductible To Date" ControlToValidate="txtCasual_todate" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txtCasual_todate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                            <td>
                                <asp:TextBox ID="txtCasual_entitle" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Entitlement." ControlToValidate="txtCasual_entitle" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtCasual_entitle" ValidChars="." />
                            </td>
                            <td>
                                <asp:TextBox ID="txtCasual_remainder" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtCasual_remainder" Display="Dynamic" ValidationGroup="submit" ErrorMessage="Enter Remainder"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtCasual_remainder" ValidChars="." />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <asp:Label ID="lblHalf_Leavetype" runat="server" Text="Half Pay Sick Leave"></asp:Label></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txthalf_fromdate" runat="server" CssClass="txtWidth" onkeyup="validCal(this)"></asp:TextBox><br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txthalf_fromdate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                            <td>
                                <asp:TextBox ID="txthalf_todate" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txthalf_todate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                            <td>
                                <asp:TextBox ID="txthalf_Entitle" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txthalf_Entitle" ValidChars="." />
                            </td>
                            <td>
                                <asp:TextBox ID="txthalf_remainder" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS         
                                <br />
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txthalf_remainder" ValidChars="." />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <asp:Label ID="lblSick_Leavetype" runat="server" Text="Sick Leave"></asp:Label></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtSick_Fromdate" runat="server" CssClass="txtWidth" onkeyup="validCal(this)"></asp:TextBox><br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ControlToValidate="txtSick_Fromdate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                            <td>
                                <asp:TextBox ID="txtSick_todate" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>

                                <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtSick_todate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                            <td>
                                <asp:TextBox ID="txtSick_Entitle" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtSick_Entitle" ValidChars="." />
                            </td>
                            <td>
                                <asp:TextBox ID="txtSick_remainder" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtSick_remainder" ValidChars="." />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <asp:Label ID="lblPriv_Leavetype" runat="server" Text="Privilege Leave"></asp:Label><%--<span class="star">*</span>--%></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPriv_fromdate" runat="server" CssClass="txtWidth" onkeyup="validCal(this)"></asp:TextBox><br />
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ErrorMessage="Enter Deductible From Date" ControlToValidate="txtPriv_fromdate" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>--%>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator11" runat="server" ControlToValidate="txtPriv_fromdate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPriv_todate" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox><br />
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ErrorMessage="Enter Deductible To Date" ControlToValidate="txtPriv_todate" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>--%>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator12" runat="server" ControlToValidate="txtPriv_todate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                            <td>
                                <asp:TextBox ID="txtPriv_Entitle" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ErrorMessage="Enter Entitlement." ControlToValidate="txtPriv_Entitle" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>--%>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtPriv_Entitle" ValidChars="." />
                            </td>
                            <td>
                                <asp:TextBox ID="txtPriv_Remainder" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="txtPriv_Remainder" Display="Dynamic" ValidationGroup="submit" ErrorMessage="Enter Remainder"></asp:RequiredFieldValidator>--%>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtPriv_Remainder" ValidChars="." />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <asp:Label ID="lblOpt_Leavetype" runat="server" Text="Optional Holiday"></asp:Label></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtOpt_fromdate" runat="server" CssClass="txtWidth" onkeyup="validCal(this)"></asp:TextBox><br />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator14" runat="server" ControlToValidate="txtOpt_fromdate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                            <td>
                                <asp:TextBox ID="txtOpt_todate" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator15" runat="server" ControlToValidate="txtOpt_todate"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                            <td>
                                <asp:TextBox ID="txtOpt_Entitle" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtOpt_Entitle" ValidChars="." />
                            </td>
                            <td>
                                <asp:TextBox ID="txtOpt_Remainder" runat="server" MaxLength="20" CssClass="txtWidth" onkeypress="return IsNumberWithOneDecimal(this,event);"></asp:TextBox>
                                DAYS<br />
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers, Custom"
                                    TargetControlID="txtOpt_Remainder" ValidChars="." />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <div>
                        <asp:Button ID="btn_submit" runat="server" class="button-sub marTop0"
                            Text="Submit" OnClick="btn_submit_Click" ValidationGroup="submit" />
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btn_submit" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
    </div>


    <style>
        .accordian-content1 {
            border: 1px solid #ccc;
            padding: 20px 10px;
            border-top: 0;
            margin-bottom: 1px;
            background: #fff;
        }

        .formholder ul li table tr td label {
            text-align: right;
            padding-right: 50px;
            margin-top: -20px;
        }

        .Edit {
            color: red;
            font-weight: bold;
        }
    </style>
</asp:Content>

