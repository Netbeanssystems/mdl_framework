<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/User.master"
    ValidateRequest="true" CodeFile="job_application.aspx.cs" Inherits="job_application" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/javascript"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js">
      
    </script>
    <script type="text/javascript">
        $.ajaxSetup({
            cache: false
        });
        $(document).ready(function () {
            $("#ddlUGDegree option").attr("title", "");
            $("#ddlUGDegree option").each(function (i) {
                this.title = this.text;
            });
            $("#ddlPGDegree option").attr("title", "");
            $("#ddlPGDegree option").each(function (i) {
                this.title = this.text;
            });
        });
    </script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III-
        var message = "";
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {

            $('#txtdob').blur(function () {
			debugger;
                var dob = $('#txtdob').val();
                var age_on = $('#hf_age_on').val();
                if (dob != '') {
                    $.ajax({
                        type: "POST",
                        url: "job_application.aspx/GetAge",

                        data: "{'args': '" + dob + "',age_on:'" + age_on + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $('#lbl_age').text(msg.d);
                            $('#hf_age').val(msg.d);
                        },
                        failure: function (msg) {
                            $('#lbl_age').text(msg.d);
                        }
                    });
                }
            });

            $('#txtdob').blur(function () {
                var dob = $('#txtdob').val();
                var age_on = $('#hf_age_on').val();
                var max = $('#hf_age_max1').val();
                var min = $('#hf_age_min1').val();
                var upperAgeAfterRelax = $('#hf_upperAgeAfterRelax').val();
                if (dob != '') {
                    $.ajax({
                        type: "POST",
                        url: "job_application.aspx/GetRelax",
                        data: "{'args': '" + dob + "',age_on:'" + age_on + "',max:'" + max + "',min:'" + min + "',upperAgeAfterRelax:'" + upperAgeAfterRelax + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $('#lbl_age_relaxation').text(msg.d);
                            $('#hf_age_relaxation').val(msg.d);
                            //Added below line to reset category for age relaxation.
                            document.getElementById('ddlCategory').selectedIndex = 0;
                            var code = document.getElementById('ddlCategory').getAttribute('onchange');
                            eval(code);
                            if (msg.d == 'Minimum age criteria not fulfilled.')
                                $('#btnSubmit').hide();
                            else
                                $('#btnSubmit').show();
                            if (msg.d != 'NO')
                                $('#lbl_year').text(' Years');
                        },
                        failure: function (msg) {
                            $('#lbl_age_relaxation').text(msg.d);
                            //Added below line to reset category for age relaxation.
                            document.getElementById('ddlCategory').selectedIndex = 0;
                            var code = document.getElementById('ddlCategory').getAttribute('onchange');
                            eval(code);
                        }
                    });
                }
            });

            $('#chkDaclaration').click(function () {
                var sts = $('#chkDaclaration').is(':checked');

                if (sts == true) {
                    $('#btnSubmit').show()
                    $('#btn_preview').hide()
                }
                else {
                    $('#btnSubmit').hide()
                    $('#btn_preview').show()
                }
            });
            $('#btnSubmit').click(function () {
                $('#hf_rex').val($('#lbl_age_relaxation').text());
                $('#chkDaclaration').attr("checked", false);
            });

            $('#btn_preview').click(function () {
                $('#hf_rex').val($('#lbl_age_relaxation').text());
            });
        });

        function ValidateInput(obj) {
            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }
        }
    </script>
    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
    </script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <%--<script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>--%>
     <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script>
    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
        function pageLoad() {
            var cal = $('#<%= txt_date_last_year_service.ClientID %>');
            $(cal).datepicker({
                changeMonth: true,
                changeYear: true,
                minDate: 'today',
                dateFormat: 'dd/mm/yy'
            });
        }


        const tabs = document.querySelectorAll('.tab-list li a');

tabs.forEach(tab => {
    tab.addEventListener('click', function () { 
        tabs.forEach(t => {
            t.removeAttribute('aria-current');
            t.parentElement.classList.remove('active');
        }); 
        this.setAttribute('aria-current', 'page');
        this.parentElement.classList.add('active');
    });
});
    </script>
    <link href="css/blockDate.css" rel="stylesheet" type="text/css" />
    <script src="js/Extension.min.js" type="text/javascript"></script>

    <div id="main-content">
        <div id="main-content-inner">
            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div class="title-grid">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </div>
            <div class="tab-content">
                <ul class="tab-list">
                    <li class="active"><a href="javascript:void(0)"  aria-current="page" >व्यक्तिगत सूचना /<br />Personal Information</a></li>
                    <li id="liEQ" runat="server"><a id="ancEQ" runat="server">शैक्षिक योग्यता /<br /> Educational Qualification</a></li>
                    <li id="liWE" runat="server"><a id="ancWE" runat="server">कार्य अनुभव /<br /> Work Experience</a></li>
                    <li id="liPS" runat="server"><a id="ancPS" runat="server">फोटो एवं हस्ताक्षर अपलोड करें /<br /> Upload Photo &amp; Signature</a></li>
                    <li id="liUD" runat="server"><a id="ancUD" runat="server">दस्तावेज अपलोड करें /<br /> Upload Documents</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages whtbgpages">
                    <div id="message" runat="server" style="text-align: center">
                        <asp:Label ID="lbl_message" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table border="1" bordercolor="#cccccc" class="colored-table for-information-table"
                            cellpadding="10" cellspacing="0" width="100%" style="border-collapse: collapse;">
                            <tr>
                                <th colspan="4" align="left">केवल सूचना के लिए/ For Information Only
                                </th>
                            </tr>
                            <tr>
                                <td align="right" width="13%">विज्ञापन संख्या / Advertisement No.:
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_advt_no" runat="server"></asp:Label>
                                </td>
                                <td align="right" width="10%"><label for="ContentPlaceHolder1_fio_lbl_age_limit ContentPlaceHolder1_fio_lbl_age_max ContentPlaceHolder1_fio_lbl_age_min">आयु सीमा / Age Limit :</label>
                                </td>
                                <td>As on
                                    <asp:Label ID="fio_lbl_age_limit" runat="server" />
                                    <br />
                                    <asp:Label ID="fio_lbl_age_max" runat="server" />
                                    Years Maximum and
                                    <asp:Label ID="fio_lbl_age_min" runat="server" />
                                    Years Minimum.
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="13%">जॉब टाईटल / Job Title :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_job_title" runat="server"></asp:Label>
                                </td>
                                <td align="right" width="10%">कुल पद / Total Post :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_total_post" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td rowspan="2" align="right" width="13%">कार्य विवरण / Job Description :
                                </td>
                                <td rowspan="2">
                                    <asp:Label ID="fio_lbl_Job_desc" runat="server" Width="400px" Style="text-align: justify;"></asp:Label>
                                </td>
                                <td align="right" width="10%">श्रेणी / Categories :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_categories" runat="server" />
                                    <br />
                                    <asp:Label ID="lblExclusivePwd" runat="server" Visible="false" />
                                </td>
                            </tr>
                            <tr>
                                <td width="11%" align="center">शैक्षिक योग्यता / Education Qualification :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_degree" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </div>
                   
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#cccccc" cellpadding="10" cellspacing="0"
                            class="colored-table prev-appinfo-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left">पिछले आवेदन की जानकारी / Previous Application Information
                                </th>
                            </tr>
                            <tr>
                                <td>क्या आपने किसी अन्य पद के लिए पहले आवेदन किया है ? / Have you applied earlier for any other post ?<span class="star">*</span>
                                    
<asp:UpdatePanel ID="UpdatePanel1111" runat="server">
    <ContentTemplate>
                                    <asp:DropDownList ID="ddlpostapplied" runat="server" initialvalue="Select" ValidationGroup="a"
                                        AutoPostBack="True" OnSelectedIndexChanged="ddlpostapplied_SelectedIndexChanged">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="Yes" Text="Yes"></asp:ListItem>
                                        <asp:ListItem Value="No" Text="No"></asp:ListItem>
                                    </asp:DropDownList>
                           
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="ddlpostapplied"
                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select option under Previous Application Information" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <br />
                                    <asp:Panel ID="Panel1" runat="server" Visible="false">
                                        <br />
                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" class="prev-appinfo-table-inner">
                                            <tr>
                                                <td>Advertisement Reference No.
                                                            <asp:TextBox ID="txt_prev_advt_ref_no" runat="server"></asp:TextBox><br/>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="Enter previous advertisment reference no."
                                                        Display="Dynamic" ControlToValidate="txt_prev_advt_ref_no" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                </td>
                                                <td>Post Applied for
                                                            <asp:TextBox ID="txt_prev_job_title" runat="server"></asp:TextBox><br/>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ErrorMessage="Enter previous post applied for."
                                                        Display="Dynamic" ControlToValidate="txt_prev_job_title" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                </td>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                              </ContentTemplate>
</asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <p><span class="star">*</span> denotes mandatory fields</p>
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table basic-info-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left" colspan="2">मूल सूचना / Basic Information
                                </th>
                            </tr>
                            <tr>
                                <td valign="middle" colspan="2">
                                    <label style="margin-right: 10px;" for="lblSalutation">
                                        पूरा नाम / Name in Full<span class="star">*</span></label>
                                    <strong>
                                        <asp:Label ID="lblSalutation" runat="server" class="width170"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="txtFirstName" runat="server" MaxLength="100" class="width170" Style="margin-right: 10px;"></asp:Label>
                                        <asp:Label ID="txtMiddleName" runat="server" MaxLength="100" class="width170" Style="margin-right: 10px;"></asp:Label>
                                        <asp:Label ID="txtLastName" runat="server" MaxLength="100" class="width170" Style="margin-right: 10px;"></asp:Label></strong>
                                </td>
                            </tr>
                            <tr>
                                <td valign="middle" colspan="2">
                                    <label style="margin-right: 10px;" id="lblFatherName">
                                        पिता का नाम / Father Name<span class="star">*</span></label>
								<div role="group" aria-labelledby="lblFatherName" style="margin-top:5px;">
								<div style="display:inline-block; margin-right:10px;">
								<label for="ddlfatherSalutation">Salutation</label>
                                    <asp:DropDownList ID="ddlfatherSalutation" runat="server" Style="margin-right: 10px; width:88px;">
                                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                        <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                        <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                     
                                        <asp:ListItem Value="Dr">Dr.</asp:ListItem>
                                    </asp:DropDownList>
									</div>
									<div style="display:inline-block; margin-right:10px;">
									<label for="txtFfirstName">First Name</label>
                                    <asp:TextBox ID="txtFfirstName" runat="server" MaxLength="20" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtFfirstName" runat="server" ErrorMessage="Father first name"
                                        Display="Dynamic" ControlToValidate="txtFfirstName" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtFfirstName"
                                        WatermarkText="First Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFfirstName" />
										</div>
										<div style="display:inline-block; margin-right:10px;">
									<label for="txtFmiddleName">Middle Name</label>	
                                    <asp:TextBox ID="txtFmiddleName" runat="server" MaxLength="20" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtFmiddleName"
                                        WatermarkText="Middle Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFmiddleName" />
										</div>
										<div style="display:inline-block; margin-right:10px;">
										<label for="txtFlastname">Last Name</label>
                                    <asp:TextBox ID="txtFlastname" runat="server" MaxLength="20" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtFlastname"
                                        WatermarkText="Last Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFlastname" />
										</div>
										</div>
                                </td>
                            </tr>
                            <tr>
                                <td width="50%" valign="middle" style="display: none">
                                    <label style="display: inline-block; vertical-align: middle" for="UpdatePanel1">
                                        Gender<span class="star">*</span></label>
                                    <%--   <asp:UpdatePanel ID="UpdatePanel1" runat="server" Style="display: inline-block; vertical-align: middle;">
                                        <ContentTemplate>--%>
                                    <asp:RadioButtonList ID="rbtnListGender" Enabled="false" runat="server" RepeatDirection="Horizontal"
                                        OnSelectedIndexChanged="rbtnListGender_SelectedIndexChanged" AutoPostBack="True">
                                        <asp:ListItem Value="Male">Male</asp:ListItem>
                                        <asp:ListItem Value="Female">Female</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="rfvrbtnListGender" runat="server" ControlToValidate="rbtnListGender"
                                        Display="Dynamic" ErrorMessage="Select gender">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                  <%--      <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlmaritaialStatus" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                                <td width="50%" valign="middle">वैवाहिक स्थिति / Marital Status<span class="star">*</span>
                                    <%-- <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>--%>
                                    <asp:DropDownList ID="ddlmaritaialStatus" runat="server" AutoPostBack="True" initialvalue="Select"
                                        OnSelectedIndexChanged="ddlmaritaialStatus_SelectedIndexChanged">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="Married" Text="Married"></asp:ListItem>
                                        <asp:ListItem Value="Unmarried" Text="Unmarried"></asp:ListItem>
                                        <asp:ListItem Value="Widower" Text="Widower"></asp:ListItem>
                                        <asp:ListItem Value="Divorcee" Text="Divorcee"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddlmaritaialStatus" runat="server" ControlToValidate="ddlmaritaialStatus"
                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select marital status" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <%--        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="rbtnListGender" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                                <td valign="middle">राष्ट्रीयता / Nationality
                                    <asp:Label ID="lbl_nationality" runat="server" Text="Indian" CssClass="boldmaroon"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="padding: 0;">
                                    <%--  <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>--%>
                                    <table cellpadding="10" cellspacing="0" width="100%">
                                        <tr id="Husband_details" runat="server" visible="false">
                                            <td valign="middle">
                                                <label style="margin-right: 20px; display: inline-block; vertical-align: middle;" for="ddlHusbandSatutaion">
                                                    Husband Name
                                                            <br />
                                                    <span class="smltxt">(in case of married women)</span>
                                                </label>
                                                <asp:DropDownList ID="ddlHusbandSatutaion" runat="server" Style="margin-right: 10px;">
                                                    <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                                    <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                                    <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                                    <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:TextBox ID="txtHfirstName" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;"  aria-describedby="RequiredFieldValidator3"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please enter first name"
                                                    Display="Dynamic" ControlToValidate="txtHfirstName" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtHfirstName"
                                                    WatermarkText="First Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                    TargetControlID="txtHfirstName" />
                                                <asp:TextBox ID="txtHmName" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;" aria-describedby="RequiredFieldValidator4" ></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please enter middle name"
                                                    Display="Dynamic" ControlToValidate="txtHmName" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtHmName"
                                                    WatermarkText="Middle Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                    TargetControlID="txtHmName" />
                                                <asp:TextBox ID="txtHlastNmae" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;" aria-describedby="RequiredFieldValidator5"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Please enter last name"
                                                    Display="Dynamic" ControlToValidate="txtHlastNmae" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtHlastNmae"
                                                    WatermarkText="Last Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                    TargetControlID="txtHlastNmae" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>ईमेल आईडी / Email ID :
                                    <asp:Label ID="txt_emailid" runat="server"></asp:Label>
                                </td>
                                <td width="50%" valign="middle">वैकल्पिक ईमेल आईडी / Alternate Email ID
                                    <asp:TextBox ID="txt_alternate_emailid" MaxLength="64" runat="server" aria-describedby="revtxt_alternate_emailid"></asp:TextBox><br/>
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_emailid" runat="server" ControlToValidate="txt_alternate_emailid"
                                        ErrorMessage="Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                        Display="Dynamic" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error :Invalid Alternate Email ID</asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <%--   <td style="display: none">--%>
                                <td>मोबाईल संख्या	 / Mobile No :
                                    <asp:Label ID="txt_mobile_no" runat="server"></asp:Label>
                                </td>
                                <td>वैकल्पिक  मोबाईल संख्या / Alternate Mobile No
                                    <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10" aria-describedby="revtxt_alternate_mobile_no"></asp:TextBox><br/>
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no" 
                                        ErrorMessage="Enter valid Mobile Number" ValidationExpression="[0-9]{10}" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Invalid Alternate Mobile No.</asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_alternate_mobile_no" />
                                </td>
                            </tr>
                            <tr>
                                <td valign="middle">निवासी राज्य / State of Domicile<span class="star">*</span>
                                    <asp:DropDownList ID="ddl_states" runat="server" aria-describedby="rfvddl_states">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddl_states" runat="server" ErrorMessage="Select State of Domicile"
                                        Display="Dynamic" InitialValue="0" ControlToValidate="ddl_states" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                </td>
                                <td valign="top">रोजगार केंद्र संख्या (यदि लागू हो) / Employment Exchange No.
                                    <asp:TextBox ID="txtEmployementExchangeNo" class="width130" MaxLength="20" runat="server"></asp:TextBox>
                                    <span class="smltxt">(if applicable)</span>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" id="tr_GateReg" runat="server">
                                    <asp:Label ID="lbl_Gate_reg" Text="GATE Registration No.:" runat="server" Font-Bold="true"
                                        ForeColor="Red" /><br />
                                    (eg. ME12345678900)
                                    <!--(Please enter registration number of the year whose GATE Score is higher)-->
                                    <asp:TextBox ID="txtGatereg" class="width130" MaxLength="13" runat="server" aria-describedby="RequiredFieldValidator11"></asp:TextBox><br/>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Please enter 13 digit GATE Registration Number"
                                        Display="Dynamic" ControlToValidate="txtGatereg" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ErrorMessage="Input to be alphanumeric of 13 characters for GATE Registration Number"
                                        ControlToValidate="txtGatereg" ValidationExpression="^.{13,13}$" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Invalid Input</asp:RegularExpressionValidator>
                                </td>
                                <td align="left" valign="top" id="tr_Test_Center" runat="server">परीक्षा केंद्र / Test Center :
                                    <asp:DropDownList ID="ddl_Test_Centre" runat="server">
                                    </asp:DropDownList>
                                </td>
                            </tr>

                        </table>
                        <br />
                        <br />
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table basic-info-table" style="border-collapse: collapse;">
                            <tr>
                                <td id="td_label1" runat="server" visible="false">
                                    <label for="lblExtraField1">
                                        <asp:Label ID="lblExtraField1" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField1" Visible="false" runat="server"></asp:TextBox>
                                </td>
                                <td id="td_label2" runat="server" visible="false">
                                    <label for="lblExtraField2">
                                        <asp:Label ID="lblExtraField2" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField2" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td id="td_label3" runat="server" visible="false">
                                    <label for="lblExtraField3">
                                        <asp:Label ID="lblExtraField3" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField3" runat="server" Visible="false"></asp:TextBox>
                                </td>
                                <td id="td_label4" runat="server" visible="false">
                                    <label for="lblExtraField4">
                                        <asp:Label ID="lblExtraField4" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField4" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr id="td_label5" runat="server" visible="false">
                                <td colspan="2">
                                    <label for="lblExtraField5">
                                        <asp:Label ID="lblExtraField5" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField5" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left" colspan="2">Age <strong>
                                    <asp:Label ID="lbl_age" runat="server"></asp:Label>
                                    <asp:Label ID="lbl_age1" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lbl_rex" runat="server" Visible="false"></asp:Label>
                                    <asp:HiddenField ID="hf_age_relaxation" runat="server" />
                                    <asp:HiddenField ID="hf_age" runat="server" />
                                    <asp:HiddenField ID="hf_age_min1" runat="server" />
                                    <asp:HiddenField ID="hf_age_max1" runat="server" />
                                    <asp:HiddenField ID="hf_age_on" runat="server" />
                                    <asp:HiddenField ID="hf_upperAgeAfterRelax" runat="server" />
                                    <%-- class="boldmaroon"--%>
                                </strong>
                                </th>
                            </tr>
                            <tr style="display: none">
                                <td valign="middle" colspan="2">
                                    <div class="flLeft">
                                        <label style="display: none" for="txtdob">
                                            Date of Birth<span class="star">*</span></label>
                                        <asp:TextBox ID="txtdob" runat="server" class="width85" aria-describedby="rfvtxtdob" OnTextChanged="txtdob_TextChanged"
                                            Style="display: none"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtdob" runat="server" ErrorMessage="Date of birth"
                                            ControlToValidate="txtdob" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                        <cc1:CalendarExtender ID="txt_job_post_date_ID" runat="server" TargetControlID="txtdob"
                                            Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtdob"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Date format in DD/MM/YYYY</asp:RegularExpressionValidator>
                                        <span style="display: none" class="smltxt">(DD/MM/YYYY)</span>
                                    </div>
                                </td>
                            </tr>
                            <tr id="physicalDetails" runat="server">
                                <td valign="top" colspan="2">
                                    <label style="display: inline-block; vertical-align: middle;" for="rbtnphysicalDetails">
                                        क्या आप दिव्यांग व्यक्ति हो? / Whether Person With Disability ?
                                    </label>
                                    <asp:RadioButtonList ID="rbtnphysicalDetails" Enabled="false" runat="server" RepeatDirection="Horizontal"
                                        OnSelectedIndexChanged="rbtnphysicalDetails_SelectedIndexChanged" AutoPostBack="True"
                                        Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                        <asp:ListItem Value="Yes">हाँ / Yes</asp:ListItem>
                                        <asp:ListItem Value="No" Selected="True">नहीं / No</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <div id="PhysicalDetail" runat="server" visible="false" style="display: inline-block; vertical-align: middle;">
                                        <span>Disability Type</span><span class="star">*</span> <span>
                                            <asp:DropDownList ID="ddl_disabilityType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_disabilityType_SelectedIndexChanged" aria-describedby="rfd1">
                                                <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                <asp:ListItem Value="VH" Text="VH"></asp:ListItem>
                                                <asp:ListItem Value="HH" Text="HH"></asp:ListItem>
                                                <asp:ListItem Value="OH" Text="OH"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfd1" runat="server" InitialValue="Select" ErrorMessage="Please select Disability type"
                                                ControlToValidate="ddl_disabilityType" Display="Dynamic" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field </asp:RequiredFieldValidator>
                                        </span>
                                        <span>% of Disability</span><span class="star">*</span> <span>
                                            <asp:DropDownList ID="ddl_Percentage_disability" runat="server" AutoPostBack="true" aria-describedby="lblPercentageError"
                                                OnSelectedIndexChanged="ddl_Percentage_disability_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:Label ID="lblPercentageError" runat="server" Text="Please select Disability percentage"
                                                Visible="false" Style="color: red"></asp:Label>
                                        </span>
                                    </div>
                                </td>
                            </tr>
                            <tr id="serviceMan" runat="server">
                                <td valign="top" colspan="2">
                                    <label style="display: inline-block; vertical-align: middle;" for="chkExServiceman">
                                       क्या आप भूतपूर्व सैनिक हो? / Are you an Ex-serviceman?
                                    </label>
                                    <asp:CheckBox ID="chkExServiceman" runat="server" AutoPostBack="True" OnCheckedChanged="chkExServiceman_CheckedChanged"  />
                                    &nbsp;&nbsp;
                                    <div style="display: inline-flex; vertical-align: top;">
                                        <asp:TextBox ID="txtexserviceman" runat="server" AutoPostBack="True"
                                            MaxLength="2" OnTextChanged="chkExServiceman_CheckedChanged" Text="0" Visible="false"></asp:TextBox>
                                        <asp:Label ID="lbl_ex_years" runat="server" Style="vertical-align: middle" Visible="false"
                                            Text="In Year"></asp:Label>
                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtexserviceman"
                                            WatermarkText="Experience In Defence(Years)">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Ex-Serviceman Service"
                                            Display="Dynamic" ControlToValidate="txtexserviceman" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txtexserviceman">
                                        </cc1:FilteredTextBoxExtender>
                                        <div id="ex_ServicemenType" runat="server" visible="false" class="mnpletss">
                                            <span>
                                                <asp:RadioButtonList ID="rbtn_ex_ServicemenType" runat="server" RepeatDirection="Horizontal"
                                                    OnSelectedIndexChanged="rbtn_ex_ServicemenType_SelectedIndexChanged" AutoPostBack="True">
                                                    <asp:ListItem Value="Retired">Retired</asp:ListItem>
                                                    <asp:ListItem Value="Still Service">Still Service</asp:ListItem>
                                                    <asp:ListItem Value="Last Year Of Service">Last Year Of Service</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </span>
                                        </div>
                                        <div id="ex_Servicemen_last_year_service" runat="server" visible="false">
                                            <label for="txt_date_last_year_service">
                                                Date of Retirement</label>
                                            <span>
                                                <asp:TextBox ID="txt_date_last_year_service" runat="server" onkeyup="validCal(this)" aria-describedby="rfv_date_last_year_service"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfv_date_last_year_service" runat="server" ErrorMessage="Select Date of last year service"
                                                    ControlToValidate="txt_date_last_year_service" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender21" runat="server" TargetControlID="txt_date_last_year_service"
                                                    Format="dd/MM/yyyy">
                                                </cc1:CalendarExtender>--%>
                                            </span>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" valign="top">क्या आप एमडीएल के कर्मचारी हो? / Are you an employee of MDL?
                                  <%--  <asp:UpdatePanel ID="UpdatePanel13" runat="server" Class="boldmaroon" Style="display: inline-block; vertical-align: top;">
                                        <ContentTemplate>--%>
                                    <asp:CheckBox ID="chkMDL" runat="server" AutoPostBack="true" OnCheckedChanged="chkMDL_CheckedChanged"
                                        Style="display: inline-block; vertical-align: top; margin-right: 10px;" />
                                    <div style="display: inline-block; vertical-align: top;">
                                        <asp:Label ID="lblmdlempid" runat="server" Visible="false" Text="Employee No">Employee No:</asp:Label>
                                        <asp:TextBox ID="txtmdlempid" runat="server" CssClass="width130" AutoPostBack="True"
                                            MaxLength="6" Text="0" Visible="false"  aria-describedby="reqmdlempid"></asp:TextBox>
                                        <asp:RequiredFieldValidator Enabled="false" Visible="false" ID="reqmdlempid" runat="server"
                                            ErrorMessage="Employee No" Display="Dynamic" ControlToValidate="txtmdlempid" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    </div>
                                    <%--             </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="chkMDL" EventName="CheckedChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <div class="keppustgr">
                                        <ul>
                                            <li>
                                                <label for="UpdatePanel4">
                                                    धर्म / Religion<span class="star">*</span></label>
                                                <%--    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                                    <ContentTemplate>--%>
                                                <asp:DropDownList ID="ddlReligion" runat="server" class="width100" aria-describedby="RequiredddlReligion">
                                                    <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                                    <asp:ListItem Value="Hindu">Hindu</asp:ListItem>
                                                    <asp:ListItem Value="Muslim">Muslim</asp:ListItem>
                                                    <asp:ListItem Value="Christian">Christian</asp:ListItem>
                                                    <asp:ListItem Value="Sikh">Sikh</asp:ListItem>
                                                    <asp:ListItem Value="Others">Others</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredddlReligion" runat="server" ControlToValidate="ddlReligion"
                                                    Display="Dynamic" ErrorMessage="Select Religion" InitialValue="Select" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtOtherReligion" runat="server" class="width130" MaxLength="50"
                                                    Visible="false"></asp:TextBox>
                                                <%--              </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger EventName="SelectedIndexChanged" ControlID="ddlReligion" />
                                                    </Triggers>
                                                </asp:UpdatePanel>--%>
                                            </li>
                                            <li>
                                                <label for="UpdatePanel5">
                                                    श्रेणी / Category<span class="star">*</span></label>
                                                <%--<asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                    <ContentTemplate>--%>
                                                <asp:DropDownList ID="ddlCategory" runat="server" aria-describedby="rfvddlCategory" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"
                                                    AutoPostBack="True">
                                                    <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                    <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                                    <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                                                    <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                                                    <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                                    <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                                </asp:DropDownList><br/>
                                                <div class="outsiderngmargins">
                                                    <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select category" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                    <div class="accordian-content" style="border: 0; padding: 0;">
                                                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                                                            class="colored-table" style="border-collapse: collapse;">
                                                            <tr>
                                                                <th align="left">पात्रता / Eligibility
                                                                </th>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <label for="lbl_age_category">
                                                                        <asp:Label ID="lbl_age_category" runat="server" class="boldmaroon"></asp:Label>
                                                                        <br />
                                                                        <asp:Label ID="lbl_job_post_for" runat="server" class="boldmaroon"></asp:Label>
                                                                    </label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </div>
                                                <%--             </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="ddlCategory" EventName="SelectedIndexChanged" />
                                                    </Triggers>
                                                </asp:UpdatePanel>--%>
                                            </li>
                                        </ul>
                                    </div>
                                    <div class="clear">
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td valign="middle">आयु छुट / Age Relaxation Sought <span class="boldmaroon">
                                    <asp:Label ID="lbl_age_relaxation" runat="server">0</asp:Label>
                                </span>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left">पत्राचार का पता / Correspondence Address
                                </th>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_line1">
                                       लाईन 1 / Line 1<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_line1" onkeypress="validateKeypressCustom();" Width="60%" MaxLength="64" aria-describedby="RequiredFieldValidator1" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter address for Line 1"
                                        Display="Dynamic" ControlToValidate="txt_line1" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_line2">
                                        लाईन 2 / Line 2<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_line2" onkeypress="validateKeypressCustom();" aria-describedby="RequiredFieldValidator2" MaxLength="64" Width="60%" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter address for Line 2"
                                        Display="Dynamic" ControlToValidate="txt_line2" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_line3">
                                        लाईन 3 / Line 3</label>
                                    <asp:TextBox ID="txt_line3"  onkeypress="validateKeypressCustom();" MaxLength="64" Width="60%" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_state">
                                        राज्य / State</label>
                                    <%--<asp:TextBox ID="txt_state" Width="60%" runat="server"></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddl_State" runat="server" Width="60%" OnSelectedIndexChanged="ddl_State_SelectedIndexChanged"
                                        AutoPostBack="true">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_city">
                                       शहर / City</label>
                                    <%--<asp:TextBox ID="txt_city" Width="60%" runat="server"></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddl_City" runat="server" Width="60%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_pin_code">
                                       पिन कोड / Pin Code</label>
                                    <asp:TextBox ID="txt_pin_code" Width="60%" runat="server" MaxLength="6" aria-describedby="revtxt_pin_code"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxt_pin_code" runat="server" ControlToValidate="txt_pin_code"
                                        ErrorMessage="Enter valid pin code" ValidationExpression="[0-9]{6}" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Invalid Pin Code</asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_pin_code" />

                                </td>
                            </tr>
                            <tr style="display: none">
                                <td>
                                    <asp:DropDownList ID="ddlUGDegree" runat="server" Width="80">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddlPGDegree" runat="server">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True"
                        ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                    <div>
                        <asp:Button ID="btnSubmit" Text="अगला / Next" runat="server"  aria-describedby="er1" OnClick="btnSubmit_Click1"
                            CssClass="button" />
                        <asp:HiddenField ID="hf_age_max" runat="server" />
                        <asp:HiddenField ID="hf_rex" runat="server" />
                        <asp:HiddenField ID="hfExclusivePwd" runat="server" />
                        <asp:HiddenField ID="HFExclusivePwdCategary" runat="server" />
                        <asp:HiddenField ID="hfPhysicalDisable" runat="server" />

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>