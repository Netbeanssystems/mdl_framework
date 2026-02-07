<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Create_Employee.aspx.cs" Inherits="EmployeePortal_Control_Create_Employee" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        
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
            var dob = $('#<%=txtDateOfRetirement.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });

            var dob1 = $('#<%=txt_date_of_birth.ClientID %>');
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

    <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var pswd = sha512($('#ContentPlaceHolder1_txtPassword').val());
            $('#ContentPlaceHolder1_hdn_pwd').val(pswd);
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
    <h2  class="accordian-heading">Bulk Upload Employee</h2>
    <div class="accordian-content1">
        <table width="100%" border="0" cellspacing="0" cellpadding="5">
            <tr width="100%">
                <td width="50%" valign="top">
                    <span class="download"><a id="href_download" runat="server">Download Employee Sample Excel</a>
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
        <asp:Label ID="lbltitle" runat="server" Text="Create Employee"></asp:Label>
    </h2>
<asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <div class="accordian-content1">
        <div id="ShowMsg" runat="server" style="color: green"></div>
        <div class="formholder keepmeleft fullwidthwrap" id="RegForm" runat="server">
            <div>
                <strong>Note:  </strong>
                <label style="font-weight: 100">Clear the browser history, in case you are not able to enter the text.</label>
                <br />
                <br />
            </div>
            <ul>
                

                <li>
                    <label>Salutation <span class="star">*</span></label>
                    <asp:DropDownList ID="ddl_salutation" runat="server">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                        <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                        <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                        <asp:ListItem Value="Doc.">Doc.</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                </li>
                <li>
                    <label>First Name <span class="star">*</span></label>
                    <asp:TextBox ID="txt_first_name" runat="server" MaxLength="20" CssClass="txtWidth" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic"  ValidationGroup="submit"></asp:RequiredFieldValidator>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                        TargetControlID="txt_first_name" />
                </li>
                <li>
                    <label>Middle Name</label>
                    <asp:TextBox ID="txt_middle_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                        TargetControlID="txt_middle_name" />
                </li>
                <li>
                    <label>Last Name <span class="star">*</span></label>
                    <asp:TextBox ID="txt_last_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox><br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Enter Last Name" ControlToValidate="txt_last_name" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>

                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                        TargetControlID="txt_last_name" />
                </li>               
                
                <li>
                    <label>Mobile No<span class="star">*</span></label>
                    <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Enter valid Mobile Number" ValidationGroup="submit"
                        ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers"
                        TargetControlID="txt_mobile_no" />
                </li>
                <li>
                    <label>Alternate Mobile No</label>
                    <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                    <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter valid Mobile Number"
                        ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                        TargetControlID="txt_alternate_mobile_no" />
                </li>
                <li>
                    <label>Primary Email<span class="star">*</span></label>
                    <asp:TextBox ID="txt_primary_email" runat="server" MaxLength="50" CssClass="txtWidth"></asp:TextBox><br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Enter Primary Email" ControlToValidate="txt_primary_email" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    <%--   <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Enter Valid Email Id eg. abc@mazdock.com" ValidationExpression="^\w+([-+.']\w+)*@mazdock.com$" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" ValidationGroup="submit"></asp:RegularExpressionValidator>

                </li>
                <li>
                    <label>Altr. Email</label>
                    <asp:TextBox ID="txt_alternate_email" runat="server" MaxLength="50" CssClass="txtWidth"></asp:TextBox><br />
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                    <div id="msg_alt_email" runat="server"></div>

                </li>

                <li>
                    <label>Date of Birth <span class="star">*</span></label>
                    <asp:TextBox ID="txt_date_of_birth" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_date_of_birth"
                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </li>                
                <li>
                    <label>Date of Retirement <span class="star">*</span></label>
                    <asp:TextBox ID="txtDateOfRetirement" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Date of Retirement" ControlToValidate="txtDateOfRetirement" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtDateOfRetirement"
                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </li>
                
                <li>
                    <label>Employee ID<span class="star">*</span></label>
                    <asp:TextBox ID="txtEmployeeID" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Employee ID" ControlToValidate="txtEmployeeID" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                </li>
                <li>
                    <label>Password <span class="star">*</span></label>
                    <asp:Button ID="btn_password" Visible="false" runat="server" Text="Generate Password" OnClick="btn_password_Click" CssClass="button"/>
                    <asp:HiddenField ID="hdn_pwd" runat="server" />
                    <asp:TextBox ID="txtPassword" onblur="sha512auth();" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter Password" ControlToValidate="txtPassword" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                </li>
               
                
                <li>
                    <asp:Button ID="btn_submit" runat="server" OnClick="btn_submit_Click" CssClass="button" Text="Submit"  ValidationGroup="submit" Width="150px" />
                </li>
            </ul>
        </div>
    </div>
        </ContentTemplate>
    <Triggers>     
        <asp:AsyncPostBackTrigger ControlID="btn_password"  EventName="Click"/>
    </Triggers>
    </asp:UpdatePanel>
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
        .Edit{
            color:red;
            font-weight:bold;
        }
    </style>
</asp:Content>

