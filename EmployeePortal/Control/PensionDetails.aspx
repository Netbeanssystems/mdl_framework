<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="PensionDetails.aspx.cs" Inherits="EmployeePortal_Control_PensionDetails" %>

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
            var dob1 = $('#<%=txt_joiningdt.ClientID %>');
            $(dob1).datepicker({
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
    <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
    <br />
    <br />

    <div align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <h2 class="accordian-heading">Bulk Upload Pension Details</h2>
    <div class="accordian-content1">
        <table width="100%" border="0" cellspacing="0" cellpadding="5">
            <tr width="100%">
                <td width="50%" valign="top">
                    <span class="download"><a id="href_download" runat="server">Download Pension Details Sample Excel</a>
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
        <asp:Label ID="lbltitle" runat="server" Text="Pension Details Add"></asp:Label>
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
                                <h2><strong>Annual Statement for the Financial Year</strong></h2>
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlYear" Style="margin-left: 5px; margin-top: 10px;"></asp:DropDownList>
                            </td>
                        </tr>
                    </table>

                    <br />
                    <div id="ShowMsg" runat="server" style="color: green"></div>
                    <div class="formholder" id="RegForm" runat="server">
                        <div>
                            <strong>Note:  </strong>
                            <label style="font-weight: 100">Clear the browser history, in case you are not able to enter the text.</label>
                            <br />
                            <br />
                        </div>
                        <ul>
                            <li>
                                <label>Employee ID <span class="star">*</span></label>
                                <asp:TextBox onkeypress="validateKeypressAllNumber();" MaxLength="20" autocomplete="off" ID="txtEmployeeId" runat="server" CssClass="txtWidth"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter Employee Id" ControlToValidate="txtEmployeeId" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label>Agency <span class="star">*</span></label>
                                <label>
                                    <asp:DropDownList ID="ddl_Agency" runat="server" Style="width: 410px;"></asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="rqf_agency" runat="server" ControlToValidate="ddl_Agency" Display="Dynamic" ErrorMessage="Please Select Agency" ValidationGroup="submit"></asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label>Policy No. <span class="star">*</span></label>
                                <asp:TextBox ID="txt_Policy" runat="server" MaxLength="20" CssClass="txtWidth" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Policy number" ControlToValidate="txt_Policy" Display="Dynamic" ValidationGroup="submit" ValidationExpression="[0-9]{10}"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txt_Policy" />
                            </li>

                            <li>
                                <label>Custromer ID<span class="star">*</span></label>
                                <asp:TextBox onkeypress="validateKeypressAllNumber();" autocomplete="off" ID="txt_customer" runat="server" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Enter customer Id" ControlToValidate="txt_customer" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                            </li>

                            <li>
                                <label>Joining Date<span class="star">*</span></label>
                                <asp:TextBox ID="txt_joiningdt" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Date of joining" ControlToValidate="txt_joiningdt" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_joiningdt"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" Display="Dynamic"></asp:RegularExpressionValidator>
                            </li>

                            <li>
                                <label>Opening Balance<span class="star">*</span></label>
                                <asp:TextBox ID="txt_opening_balance" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter opening balance." ControlToValidate="txt_opening_balance" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic" ControlToValidate="txt_opening_balance" ErrorMessage="Enter valid data" ValidationGroup="submit"
                                    ValidationExpression="[\$]*\$?\d+((,\d{1,12})+)?(\.\d{1,2})?"></asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers, Custom" ValidChars=".," TargetControlID="txt_opening_balance" />
                            </li>
                            <li>
                                <label>Contribution<span class="star">*</span></label>
                                <asp:TextBox ID="txt_Contribution" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="rqf_contribution" runat="server" ControlToValidate="txt_Contribution" Display="Dynamic" ValidationGroup="submit" ErrorMessage="Enter contribution amount"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_Contribution" ErrorMessage="Enter contribution amount" ValidationExpression="[\$]*\$?\d+((,\d{1,12})+)?(\.\d{1,2})?" Display="Dynamic" ValidationGroup="submit"></asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers, Custom" ValidChars=".," TargetControlID="txt_Contribution" />
                            </li>

                            <li>
                                <label>Interest<span class="star">*</span></label>
                                <asp:TextBox ID="txt_Interest" runat="server" MaxLength="50" CssClass="txtWidth"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Enter Interest amount" ControlToValidate="txt_Interest" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_Interest" ErrorMessage="Enter valid data" ValidationGroup="submit" Display="Dynamic"
                                    ValidationExpression="[\$]*\$?\d+((,\d{1,12})+)?(\.\d{1,2})?"></asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers, Custom"
                                    ValidChars=".," TargetControlID="txt_Interest" />
                            </li>

                            <li>
                                <label>Claims/Adj<span class="star">*</span></label>
                                <asp:TextBox ID="txt_claims" runat="server" MaxLength="50" CssClass="txtWidth"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Enter claims" ControlToValidate="txt_claims" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_claims" ErrorMessage="Enter valid data" ValidationGroup="submit" Display="Dynamic"
                                    ValidationExpression="[\$]*\$?\d+((,\d{1,12})+)?(\.\d{1,2})?"></asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers, Custom" ValidChars=".," TargetControlID="txt_claims" />
                            </li>

                            <li>
                                <label>FM Charges<span class="star">*</span></label>
                                <asp:TextBox ID="txt_fmcharges" runat="server" MaxLength="50" autocomplete="off" CssClass="txtWidth"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter first month charges" ControlToValidate="txt_fmcharges" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_fmcharges" ErrorMessage="Enter valid data" ValidationGroup="submit" Display="Dynamic"
                                    ValidationExpression="[\$]*\$?\d+((,\d{1,12})+)?(\.\d{1,2})?"></asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers, Custom" ValidChars=".," TargetControlID="txt_fmcharges" />
                            </li>
                            <li>
                                <label>GST <span class="star">*</span></label>
                                <asp:TextBox ID="txt_GST" runat="server" MaxLength="50" autocomplete="off" CssClass="txtWidth"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter GST" ControlToValidate="txt_GST" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ControlToValidate="txt_GST" ErrorMessage="Enter valid data" ValidationGroup="submit" Display="Dynamic"
                                    ValidationExpression="[\$]*\$?\d+((,\d{1,12})+)?(\.\d{1,2})?"></asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers, Custom" ValidChars=".," TargetControlID="txt_GST" />
                            </li>

                            <li>
                                <label>Closing Balance<span class="star">*</span></label>
                                <asp:TextBox ID="txt_Closingbalance" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Closing Balance" ControlToValidate="txt_Closingbalance" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ControlToValidate="txt_Closingbalance" ErrorMessage="Enter valid data" ValidationGroup="submit" Display="Dynamic"
                                    ValidationExpression="[\$]*\$?\d+((,\d{1,12})+)?(\.\d{1,2})?"></asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers, Custom" ValidChars=".," TargetControlID="txt_Closingbalance" />
                            </li>
                            <li>
                                <asp:Button ID="btn_submit" runat="server" OnClick="btn_submit_Click" CssClass="button" Text="Submit" ValidationGroup="submit" Width="150px" />
                            </li>
                        </ul>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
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

