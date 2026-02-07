<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Create_Employee.aspx.cs" Inherits="OnlinePortal_Control_Create_Employee" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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

            var dob2 = $('#<%=txtDateOfSurrenderSelf.ClientID %>');
            $(dob2).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });

            var dob3 = $('#<%=txtDateOfSurrenderSpouse.ClientID %>');
            $(dob3).datepicker({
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

        function validatefile(id) {
            var uploadField = document.getElementById(id);
            var filePath = uploadField.value;
            var fileSize = uploadField.files[0].size
            var allowedExtensions = /(\.pdf|\.pdf)$/i;
            if (!allowedExtensions.exec(filePath)) {
                alert("Only '.pdf' formats are allowed.");
                uploadField.value = '';
            }
            else {
                if (fileSize > 2000000) {
                    alert("Maximum file size limit is 2 MB.");
                    uploadField.value = "";
                };
            }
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
    <h2 data-id="basic-info" class="accordian-heading">Bulk Upload Employee</h2>
    <div class="accordian-content1">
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
                            <label>Category <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_category" runat="server" OnSelectedIndexChanged="ddl_category_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Y">Executive</asp:ListItem>
                                <asp:ListItem Value="N">Non Executive</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ControlToValidate="ddl_category" InitialValue="0" runat="server" ErrorMessage="Please select Category" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>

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
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>First Name <span class="star">*</span></label>
                            <asp:TextBox ID="txt_first_name" runat="server" onkeypress="validateKeypressAlpha();" MaxLength="20" CssClass="txtWidth" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic"></asp:RequiredFieldValidator>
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
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Enter Last Name" ControlToValidate="txt_last_name" Display="Dynamic"></asp:RequiredFieldValidator>

                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_last_name" />
                        </li>
                        <li>
                            <label>Permanent Address</label>
                            <asp:TextBox ID="txtPAddress" runat="server" MaxLength="500" CssClass="txtWidth"></asp:TextBox><br />
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="<br/>Enter Permanent Address" ControlToValidate="txtPAddress" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                        </li>
                        <li>
                            <label>Correspondence Address</label>
                            <asp:TextBox ID="txtCAddress" runat="server" MaxLength="500" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Landline No.</label>
                            <asp:TextBox ID="txtLandlineNo" runat="server" MaxLength="15" CssClass="txtWidth"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers, Custom"
                                ValidChars="-+ " TargetControlID="txtLandlineNo" />
                        </li>
                        <li>
                            <label>मोबाईल सं / Mobile No</label>
                            <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Enter valid Mobile Number"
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
                            <label>मुख्य ईमेल / Primary Email</label>
                            <asp:TextBox ID="txt_primary_email" runat="server" MaxLength="64" CssClass="txtWidth"></asp:TextBox><br />
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Primary Email" ControlToValidate="txt_primary_email" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            <%--   <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Enter Valid Email Id eg. abc@mazdock.com" ValidationExpression="^\w+([-+.']\w+)*@mazdock.com$" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>

                        </li>
                        <li>
                            <label>वैकल्पिक ईमेल / Altr. Email</label>
                            <asp:TextBox ID="txt_alternate_email" runat="server" MaxLength="64" CssClass="txtWidth"></asp:TextBox><br />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                            <div id="msg_alt_email" runat="server"></div>

                        </li>

                        <li>
                            <label>जन्मतिथि / Date of Birth </label>
                            <asp:TextBox ID="txt_date_of_birth" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_date_of_birth"
                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>

                        <li>
                            <label>लिंग / Gender  </label>
                            <asp:DropDownList ID="ddl_gender" runat="server" CssClass="ddlWidth">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" ErrorMessage="Please select Gender"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Date of Retirement <span class="star">*</span></label>
                            <asp:TextBox ID="txtDateOfRetirement" runat="server" autocomplete="off" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Date of Retirement" ControlToValidate="txtDateOfRetirement" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtDateOfRetirement"
                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>
                        <li>
                            <label>Retired As (Designation)<span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_Designation" runat="server" MaxLength="20" CssClass="txtWidth" Visible="false"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvddldesg" runat="server" ErrorMessage="Enter Designation" ControlToValidate="ddl_Designation" Display="Dynamic" InitialValue="0" Enabled="false"></asp:RequiredFieldValidator>
                            <asp:TextBox ID="txtDesignation" runat="server" CssClass="txtWidth" Visible="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvtxtdesg" runat="server" ErrorMessage="Enter Designation" ControlToValidate="txtDesignation" Display="Dynamic" Enabled="false"></asp:RequiredFieldValidator>
                        </li>
                        <li class="ulfw">
                            <label>Employee Bank Details:</label>
                        </li>
                        <li>
                            <label>Employee Bank Name</label>
                            <asp:TextBox ID="txtEmpBankName" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee Bank Address</label>
                            <asp:TextBox ID="txtEmpBankAddress" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee IFSC Code</label>
                            <asp:TextBox ID="txtEmpIFSCCode" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee MICR Code</label>
                            <asp:TextBox ID="txtEmpMICRCode" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee A/c Number</label>
                            <asp:TextBox ID="txtEmpAccountNumber" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse Name</label>
                            <asp:TextBox ID="txtSpouseName" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse Mobile Number</label>
                            <asp:TextBox ID="txtSpouseMobile" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txtSpouseMobile" ErrorMessage="Enter valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                TargetControlID="txtSpouseMobile" />
                        </li>
                        <li>
                            <label>Spouse Email ID</label>
                            <asp:TextBox ID="txtSpouseEmailId" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ControlToValidate="txtSpouseEmailId" ErrorMessage="<br/>Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>
                        <li class="ulfw">
                            <label>Spouse Bank details</label>
                        </li>
                        <li>
                            <label>Spouse Bank Name</label>
                            <asp:TextBox ID="txtSpouseBankName" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse Bank Address</label>
                            <asp:TextBox ID="txtSpouseBankAddress" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse IFSC Code</label>
                            <asp:TextBox ID="txtSpouseIFSC" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse MICR Code</label>
                            <asp:TextBox ID="txtSpouseMICR" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse A/c Number</label>
                            <asp:TextBox ID="txtSpouseAccountNumber" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>

                        <li>
                            <label>
                                Physically / Mentally
                                <br />
                                Challenged Child Name</label>
                            <asp:TextBox ID="txtPhysicallyMentallyChallengedChildName" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>


                        <li style="display: none">
                            <label>Pension ID</label>
                            <asp:TextBox ID="txtPensionID" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Enter Pension ID" ControlToValidate="txtPensionID" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                        </li>

                        <li style="display: none">
                            <label>Corpus Amount</label>
                            <asp:TextBox ID="txtCorpusAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers"
                                TargetControlID="txtCorpusAmount" />
                        </li>
                        <li style="display: none">
                            <label>Annuity Amount</label>
                            <asp:TextBox ID="txtAnnuityAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers"
                                TargetControlID="txtAnnuityAmount" />
                        </li>
                        <li style="display: none">
                            <label>Current Rate of Interest</label>
                            <asp:TextBox ID="txtCurrentRateOfInterest" runat="server" MaxLength="20" Style="font-style: normal!important; font-stretch: expanded !important;" CssClass="txtWidth"></asp:TextBox>
                            <%--  <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers"
                                TargetControlID="txtCurrentRateOfInterest" />--%>
                        </li>

                        <li style="display: none">
                            <label>list of hospitals </label>
                            <a href="a_PRMS">Click here to view link</a>
                        </li>
                        <li class="rediobtnclass">
                            <label>Self Expire</label>
                            <asp:RadioButtonList ID="rbtn_Self_Expire" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtn_Self_Expire_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                <asp:ListItem Value="N">No</asp:ListItem>
                            </asp:RadioButtonList>
                            <%-- <asp:RequiredFieldValidator ID="rfvrbtn_Self_Expire" runat="server" ControlToValidate="rbtn_Self_Expire"
                        Display="Dynamic" ErrorMessage="Select Self Expire"></asp:RequiredFieldValidator>--%>
                        </li>

                        <li class="rediobtnclass">
                            <label>Spouse Expire  </label>
                            <div class="radio1">
                                <asp:RadioButtonList ID="rbtn_Spouse_Expire" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtn_Spouse_Expire_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Value="Y">Yes</asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                            <%--   <asp:RequiredFieldValidator ID="rfv_rbtn_Spouse_Expire" runat="server" ControlToValidate="rbtn_Spouse_Expire"
                        Display="Dynamic" ErrorMessage="Select Spouse Expire"></asp:RequiredFieldValidator>--%>
                        </li>
                        <li>
                            <label>Date Of Surrender(Self)<span class="star" id="span1" runat="server" visible="false">*</span></label>
                            <asp:TextBox ID="txtDateOfSurrenderSelf" runat="server" autocomplete="off" onkeyup="validCal(this)" MaxLength="100" CssClass="txtWidth" Enabled="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_DateOfSurrenderSelf" runat="server" ControlToValidate="txtDateOfSurrenderSelf" Enabled="false" ErrorMessage="Enter Self Surrender Date"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Date Of Surrender(Spouse)<span class="star" id="span2" runat="server" visible="false">*</span></label>
                            <asp:TextBox ID="txtDateOfSurrenderSpouse" runat="server" autocomplete="off" onkeyup="validCal(this)" MaxLength="100" CssClass="txtWidth" Enabled="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_DateOfSurrenderSpouse" runat="server" ControlToValidate="txtDateOfSurrenderSpouse" Enabled="false" ErrorMessage="Enter Enter Spouse Surrender Date"></asp:RequiredFieldValidator>

                        </li>
                        <li>
                            <label>Employee ID<span class="star">*</span></label>
                            <asp:TextBox ID="txtEmployeeID" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Employee ID" ControlToValidate="txtEmployeeID" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Password <span class="star">*</span></label>
                            <asp:TextBox ID="txtPassword" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                            <asp:HiddenField ID="hdn_pwd" runat="server" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter Password" ControlToValidate="txtPassword" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>



                        <li style="display: none">
                            <div class="tablewrap">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <div>
                                            <asp:Label ID="lblContractsDocuments" runat="server"></asp:Label>
                                        </div>
                                        <asp:GridView ID="GVCOntractDocuments" runat="server" AutoGenerateColumns="false" Visible="false" class="classic-table"
                                            OnRowDataBound="GVCOntractDocuments_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Document Title">
                                                    <ItemTemplate>
                                                        <asp:Label ID="txtDocumentTitle" Text='<%#Eval("Document_Name") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Documemt File">
                                                    <ItemTemplate>
                                                        <div class="pdfspoorty">
                                                            <asp:Label ID="lblDocument_PDF" runat="server" Text='<%#Eval("Document_PDF") %>' Visible="false"></asp:Label>
                                                            <a id="a_lblDocument_PDF" runat="server" target="_blank"><%#Eval("Document_PDF") %></a>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Remove">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("PRMS_Doc_Id") %>'
                                                            ImageUrl="../images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                            OnClick="imgbtndelete_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </li>
                        <li class="thefilesupplier" style="display: none">
                            <label>
                                Enter Numbers of PRMS
                                <br />
                                ID you want to uplaod</label>
                            <br />
                            <asp:TextBox ID="txtNumbers" runat="server" MaxLength="2" Width="100px" />
                            <asp:RequiredFieldValidator ID="rfv_txtNumbers" runat="server" ErrorMessage="Enter Number" ControlToValidate="txtNumbers" Display="Dynamic" ValidationGroup="GenerateRow"></asp:RequiredFieldValidator>
                            <cc1:FilteredTextBoxExtender ID="fte_txtNumbsers" runat="server" FilterType="Numbers, Custom" TargetControlID="txtNumbers" />
                        </li>
                        <li style="display: none">
                            <label></label>
                            <asp:Button ID="btnGenerateRow" runat="server" OnClick="GenerateRows" Text="Generate Rows" ValidationGroup="GenerateRow" Width="150px" CssClass="button" />
                        </li>
                        <li style="display: none">
                            <br />
                            <div class="tablewrap">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" class="classic-table">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Document Title">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Documemt File <br/> (Allowed only PDF file)">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuTitleFile" runat="server" onchange="validatefile(this.id)" Width="200px" />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="Invalid File!"
                                                    ValidationExpression="^[^.]+([.]PDF|[.]pdf)$" ControlToValidate="fuTitleFile"></asp:RegularExpressionValidator>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </li>
                        <li>
                            <label></label>
                            <asp:Button ID="btn_submit" runat="server" OnClientClick="return sha512auth();" OnClick="btn_Submit_Click" CssClass="button" Text="Submit" Width="150px" />
                        </li>
                    </ul>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="rbtn_Self_Expire" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="rbtn_Spouse_Expire" EventName="SelectedIndexChanged" />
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

        .Edit {
            color: red;
            font-weight: bold;
        }
    </style>
</asp:Content>
