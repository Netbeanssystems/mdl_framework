<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/User.master"
    ValidateRequest="true" CodeFile="job_application.aspx.cs" Inherits="job_application" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <%--   <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>--%>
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
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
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
                            //Added on 13/06/2013 by Umang Patel.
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
                            //Added on 13/06/2013 by Umang Patel.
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
        //Added function Validate input in order to get name fields in UpperCase
        //Also Added OnKeyUp event to each name textbox
        //Added by Umang Patel to resolve issue no.'u'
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
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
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
            });
        }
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
                    <li class="active"><a href="javascript:void(0)">व्यक्तिगत सूचना /<br />Personal Information</a></li>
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
                                <td align="right" width="10%">आयु सीमा / Age Limit :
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
                    <!--<div class="accordian-content" style="border:0; padding:0; margin-bottom:20px;">
                                  <table style="width: 100%" cellpadding="10" cellspacing="0" class="colored-table applicant-table">
                                    <tr>
                                        <th align="left">Applicant's Detail</th>
                                    </tr>
                                    <tr>
                                      <td><table style="width: 100%; border-collapse: collapse;">
                                          <tr>
                                          <td style="text-align: right"><span class="wizardProgress">Steps:</span></td>
                                          <asp:Repeater ID="SideBarList" runat="server">
                                              <ItemTemplate>
                                              <td class="stepBreak">&nbsp;</td>
                                            </ItemTemplate>
                                            </asp:Repeater>
                                        </tr>
                                        </table></td>
                                    </tr>
                                  </table>
                              </div>-->
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <%--   <asp:UpdatePanel ID="Updatepanell1" runat="server">
                            <ContentTemplate>--%>
                        <table width="100%" border="1" bordercolor="#cccccc" cellpadding="10" cellspacing="0"
                            class="colored-table prev-appinfo-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left">पिछले आवेदन की जानकारी / Previous Application Information
                                </th>
                            </tr>
                            <tr>
                                <td>क्या आपने किसी अन्य पद के लिए पहले आवेदन किया है ? / Have you applied earlier for any other post ?<span class="star">*</span>
                                    <asp:DropDownList ID="ddlpostapplied" runat="server" initialvalue="Select" ValidationGroup="a"
                                        AutoPostBack="True" OnSelectedIndexChanged="ddlpostapplied_SelectedIndexChanged">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="Yes" Text="Yes"></asp:ListItem>
                                        <asp:ListItem Value="No" Text="No"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="ddlpostapplied"
                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select option under Previous Application Information">*</asp:RequiredFieldValidator>
                                    <br />
                                    <asp:Panel ID="Panel1" runat="server" Visible="false">
                                        <br />
                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" class="prev-appinfo-table-inner">
                                            <tr>
                                                <td>Advertisement Reference No.
                                                            <asp:TextBox ID="txt_prev_advt_ref_no" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="Enter previous advertisment reference no."
                                                        Display="Dynamic" ControlToValidate="txt_prev_advt_ref_no">*</asp:RequiredFieldValidator>
                                                </td>
                                                <td>Post Applied for
                                                            <asp:TextBox ID="txt_prev_job_title" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ErrorMessage="Enter previous post applied for."
                                                        Display="Dynamic" ControlToValidate="txt_prev_job_title">*</asp:RequiredFieldValidator>
                                                </td>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                        <%--   </ContentTemplate>
                        </asp:UpdatePanel>--%>
                    </div>
                    <!--<div class="accordian-content" style="border:0; padding:0; margin-bottom:20px;">
                                    <table width="100%" border="1" bordercolor="#cccccc" cellspacing="0" cellpadding="10" class="colored-table" style="border-collapse:collapse;">
                                      <tr>
                                        <th colspan="2" align="left">Apply for</th>
                                      </tr>
                                      <tr>
                                        <td width="165" align="right" valign="middle">Advertisement No.: </td>
                                        <td align="left" valign="top" class="boldmaroon"><asp:Label ID="lbl_adv_no" runat="server"></asp:Label></td>
                                      </tr>
                                      <tr>
                                        <td align="right" valign="top">Job Title : </td>
                                        <td align="left" valign="top" class="boldmaroon"><asp:Label ID="lbl_job_title" runat="server"></asp:Label></td>
                                      </tr>
                                    </table>
                                  </div>-->
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table basic-info-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left" colspan="2">मूल सूचना / Basic Information
                                </th>
                            </tr>
                            <tr>
                                <td valign="middle" colspan="2">
                                    <label style="margin-right: 10px;">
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
                                    <label style="margin-right: 10px;">
                                        पिता का नाम / Father Name<span class="star">*</span></label>
                                    <asp:DropDownList ID="ddlfatherSalutation" runat="server" Style="margin-right: 10px; width:88px;">
                                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                        <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                        <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                        <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFfirstName" runat="server" MaxLength="20" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtFfirstName" runat="server" ErrorMessage="Father first name"
                                        Display="Dynamic" ControlToValidate="txtFfirstName">*</asp:RequiredFieldValidator>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtFfirstName"
                                        WatermarkText="First Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFfirstName" />
                                    <asp:TextBox ID="txtFmiddleName" runat="server" MaxLength="20" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtFmiddleName"
                                        WatermarkText="Middle Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFmiddleName" />
                                    <asp:TextBox ID="txtFlastname" runat="server" MaxLength="20" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtFlastname"
                                        WatermarkText="Last Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFlastname" />
                                </td>
                            </tr>
                            <tr>
                                <td width="50%" valign="middle" style="display: none">
                                    <label style="display: inline-block; vertical-align: middle">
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
                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select marital status">*</asp:RequiredFieldValidator>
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
                                                <label style="margin-right: 20px; display: inline-block; vertical-align: middle;">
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
                                                <asp:TextBox ID="txtHfirstName" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please enter first name"
                                                    Display="Dynamic" ControlToValidate="txtHfirstName">*</asp:RequiredFieldValidator>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtHfirstName"
                                                    WatermarkText="First Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                    TargetControlID="txtHfirstName" />
                                                <asp:TextBox ID="txtHmName" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please enter middle name"
                                                    Display="Dynamic" ControlToValidate="txtHmName">*</asp:RequiredFieldValidator>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtHmName"
                                                    WatermarkText="Middle Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                    TargetControlID="txtHmName" />
                                                <asp:TextBox ID="txtHlastNmae" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Please enter last name"
                                                    Display="Dynamic" ControlToValidate="txtHlastNmae">*</asp:RequiredFieldValidator>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtHlastNmae"
                                                    WatermarkText="Last Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                    TargetControlID="txtHlastNmae" />
                                            </td>
                                        </tr>
                                    </table>
                                    <%--                 </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlmaritaialStatus" EventName="SelectedIndexChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="rbtnListGender" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                            </tr>
                            <tr>
                                <%-- <td style="display: none">--%>
                                <td>ईमेल आईडी / Email ID :
                                    <asp:Label ID="txt_emailid" runat="server"></asp:Label>
                                </td>
                                <td width="50%" valign="middle">वैकल्पिक ईमेल आईडी / Alternate Email ID
                                    <asp:TextBox ID="txt_alternate_emailid" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_emailid" runat="server" ControlToValidate="txt_alternate_emailid"
                                        ErrorMessage="Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <%--   <td style="display: none">--%>
                                <td>मोबाईल संख्या	 / Mobile No :
                                    <asp:Label ID="txt_mobile_no" runat="server"></asp:Label>
                                </td>
                                <td>वैकल्पिक  मोबाईल संख्या / Alternate Mobile No
                                    <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no"
                                        ErrorMessage="Enter valid Mobile Number" ValidationExpression="[0-9]{10}">*</asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_alternate_mobile_no" />
                                </td>
                            </tr>
                            <tr>
                                <td valign="middle">निवासी राज्य / State of Domicile<span class="star">*</span>
                                    <asp:DropDownList ID="ddl_states" runat="server">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddl_states" runat="server" ErrorMessage="Select State of Domicile"
                                        Display="Dynamic" InitialValue="0" ControlToValidate="ddl_states">*</asp:RequiredFieldValidator>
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
                                    <asp:TextBox ID="txtGatereg" class="width130" MaxLength="13" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Please enter 13 digit GATE Registration Number"
                                        Display="Dynamic" ControlToValidate="txtGatereg">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ErrorMessage="Input to be alphanumeric of 13 characters for GATE Registration Number"
                                        ControlToValidate="txtGatereg" ValidationExpression="^.{13,13}$">*</asp:RegularExpressionValidator>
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
                                    <label>
                                        <asp:Label ID="lblExtraField1" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField1" Visible="false" runat="server"></asp:TextBox>
                                </td>
                                <td id="td_label2" runat="server" visible="false">
                                    <label>
                                        <asp:Label ID="lblExtraField2" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField2" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td id="td_label3" runat="server" visible="false">
                                    <label>
                                        <asp:Label ID="lblExtraField3" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField3" runat="server" Visible="false"></asp:TextBox>
                                </td>
                                <td id="td_label4" runat="server" visible="false">
                                    <label>
                                        <asp:Label ID="lblExtraField4" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField4" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr id="td_label5" runat="server" visible="false">
                                <td colspan="2">
                                    <label>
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
                                        <label style="display: none">
                                            Date of Birth<span class="star">*</span></label>
                                        <asp:TextBox ID="txtdob" runat="server" class="width85" OnTextChanged="txtdob_TextChanged"
                                            Style="display: none"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtdob" runat="server" ErrorMessage="Date of birth"
                                            ControlToValidate="txtdob">*</asp:RequiredFieldValidator>
                                        <cc1:CalendarExtender ID="txt_job_post_date_ID" runat="server" TargetControlID="txtdob"
                                            Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtdob"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic">*</asp:RegularExpressionValidator>
                                        <span style="display: none" class="smltxt">(DD/MM/YYYY)</span>
                                    </div>
                                </td>
                            </tr>
                            <tr id="physicalDetails" runat="server">
                                <td valign="top" colspan="2">
                                    <label style="display: inline-block; vertical-align: middle;">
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
                                            <asp:DropDownList ID="ddl_disabilityType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_disabilityType_SelectedIndexChanged">
                                                <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                <asp:ListItem Value="VH" Text="VH"></asp:ListItem>
                                                <asp:ListItem Value="HH" Text="HH"></asp:ListItem>
                                                <asp:ListItem Value="OH" Text="OH"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfd1" runat="server" InitialValue="Select" ErrorMessage="Please select Disability type"
                                                ControlToValidate="ddl_disabilityType" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </span><span>% of Disability</span><span class="star">*</span> <span>
                                            <asp:DropDownList ID="ddl_Percentage_disability" runat="server" AutoPostBack="true"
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
                                    <label style="display: inline-block; vertical-align: middle;">
                                       क्या आप भूतपूर्व सैनिक हो? / Are you an Ex-serviceman?
                                    </label>
                                    <asp:CheckBox ID="chkExServiceman" runat="server" AutoPostBack="True" OnCheckedChanged="chkExServiceman_CheckedChanged" />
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
                                            Display="Dynamic" ControlToValidate="txtexserviceman">*</asp:RequiredFieldValidator>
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
                                            <label>
                                                Date of Retirement</label>
                                            <span>
                                                <asp:TextBox ID="txt_date_last_year_service" runat="server" onkeyup="validCal(this)"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfv_date_last_year_service" runat="server" ErrorMessage="Select Date of last year service"
                                                    ControlToValidate="txt_date_last_year_service">*</asp:RequiredFieldValidator>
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
                                            MaxLength="6" Text="0" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator Enabled="false" Visible="false" ID="reqmdlempid" runat="server"
                                            ErrorMessage="Employee No" Display="Dynamic" ControlToValidate="txtmdlempid">*</asp:RequiredFieldValidator>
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
                                                <label>
                                                    धर्म / Religion<span class="star">*</span></label>
                                                <%--    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                                    <ContentTemplate>--%>
                                                <asp:DropDownList ID="ddlReligion" runat="server" class="width100">
                                                    <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                                    <asp:ListItem Value="Hindu">Hindu</asp:ListItem>
                                                    <asp:ListItem Value="Muslim">Muslim</asp:ListItem>
                                                    <asp:ListItem Value="Christian">Christian</asp:ListItem>
                                                    <asp:ListItem Value="Sikh">Sikh</asp:ListItem>
                                                    <asp:ListItem Value="Others">Others</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredddlReligion" runat="server" ControlToValidate="ddlReligion"
                                                    Display="Dynamic" ErrorMessage="Select Religion" InitialValue="Select">*</asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtOtherReligion" runat="server" class="width130" MaxLength="50"
                                                    Visible="false"></asp:TextBox>
                                                <%--              </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger EventName="SelectedIndexChanged" ControlID="ddlReligion" />
                                                    </Triggers>
                                                </asp:UpdatePanel>--%>
                                            </li>
                                            <li>
                                                <label>
                                                    श्रेणी / Category<span class="star">*</span></label>
                                                <%--  <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                    <ContentTemplate>--%>
                                                <asp:DropDownList ID="ddlCategory" runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"
                                                    AutoPostBack="True">
                                                    <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                    <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                                    <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                                                    <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                                    <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                                </asp:DropDownList>
                                                <div class="outsiderngmargins">
                                                    <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select category">*</asp:RequiredFieldValidator>
                                                    <div class="accordian-content" style="border: 0; padding: 0;">
                                                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                                                            class="colored-table" style="border-collapse: collapse;">
                                                            <tr>
                                                                <th align="left">पात्रता / Eligibility
                                                                </th>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <label>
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
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                       लाईन 1 / Line 1<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_line1" Width="60%" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter address for Line 1"
                                        Display="Dynamic" ControlToValidate="txt_line1">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                        लाईन 2 / Line 2<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_line2" Width="60%" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter address for Line 2"
                                        Display="Dynamic" ControlToValidate="txt_line2">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                        लाईन 3 / Line 3</label>
                                    <asp:TextBox ID="txt_line3" Width="60%" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                        राज्य / State</label>
                                    <%--<asp:TextBox ID="txt_state" Width="60%" runat="server"></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddl_State" runat="server" Width="60%" OnSelectedIndexChanged="ddl_State_SelectedIndexChanged"
                                        AutoPostBack="true">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                       शहर / City</label>
                                    <%--<asp:TextBox ID="txt_city" Width="60%" runat="server"></asp:TextBox>--%>
                                    <asp:DropDownList ID="ddl_City" runat="server" Width="60%">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                       पिन कोड / Pin Code</label>
                                    <asp:TextBox ID="txt_pin_code" Width="60%" runat="server" MaxLength="6"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxt_pin_code" runat="server" ControlToValidate="txt_pin_code"
                                        ErrorMessage="Enter valid pin code" ValidationExpression="[0-9]{6}">*</asp:RegularExpressionValidator>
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
                        <asp:Button ID="btnSubmit" Text="अगला / Next" runat="server" OnClick="btnSubmit_Click1"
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
