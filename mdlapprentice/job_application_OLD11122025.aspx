<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLApprentice/User.master" ValidateRequest="true" CodeFile="job_application.aspx.cs" Inherits="job_application" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="HTMLEditor" %>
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
        //Disable right click script III- 
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
        //function clickIE() { if (document.all) { (message); return false; } }
        //function clickNS(e) {
        //    if
        //    (document.layers || (document.getElementById && !document.all)) {
        //        if (e.which == 2 || e.which == 3) { (message); return false; }
        //    }
        //}
        //if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        //else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        //document.oncontextmenu = new Function("return false")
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
        function ValidateInput(obj) {

            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }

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
    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
    </script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <link href="css/blockDate.css" rel="stylesheet" type="text/css" />
    <script src="js/Extension.min.js" type="text/javascript"></script>
    <div id="main-content">
        <div id="main-content-inner">
            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <h2 class="title-grids">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </h2>
            <div class="tab-content">
                <ul class="tab-list">
                    <li class="active"><a href="javascript:void(0)" aria-current="page" >Personal Information</a></li>
                    <li id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational Qualification</a></li>
                    <li id="liPaI" runat="server"><a id="ancPaI" runat="server">Parent Info</a></li>
                    <li id="liPS" runat="server"><a id="ancPS" runat="server">Upload Photo &amp; Signature</a></li>
                    <li id="liUD" runat="server"><a id="ancUD" runat="server">Upload Documents</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages whtbgpages">
                    <div id="message" runat="server" style="text-align: center">
                        <asp:Label ID="lbl_message" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table border="1" bordercolor="#cccccc" class="colored-table for-information-table"
                            cellpadding="10" cellspacing="0" width="100%" style="border-collapse: collapse;">
                            <tr>
                                <th colspan="4" align="left">For Information Only
                                </th>
                            </tr>
                            <tr>
                                <td align="right" width="13%">Advertisement No.:
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_advt_no" runat="server"></asp:Label>
                                </td>
                                <td align="right" width="10%">Age Limit :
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
                                <td align="right" width="13%">Job Title :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_job_title" runat="server"></asp:Label>
                                </td>
                                <td align="right" width="10%">Total Post :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_total_post" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td rowspan="2" align="right" width="13%">Job Description :
                                </td>
                                <td rowspan="2">
                                    <asp:Label ID="fio_lbl_Job_desc" runat="server" Width="400px" Style="text-align: justify;"></asp:Label>
                                </td>
                                <td align="right" width="10%">Categories :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_categories" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td width="11%" align="center">Education Qualification :
                                </td>
                                <td>
                                    <asp:Label ID="lblQualiRequired" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trNATS" runat="server" visible="false">
                                <td width="13%" align="center">NATS Portal Enrolment ID:
                                </td>
                                <td colspan="3">
                                    <asp:TextBox ID="txt_NATS_id" runat="server" Width="30%" MaxLength="20"></asp:TextBox>
                                     
       
     <a href="/images/pdf/student_manual_NATS.pdf" target="_blank">NATS 2.0 Portal Student Manual</a>
    <!-- Information link button -->
   <%-- <asp:LinkButton ID="lnkInfo" runat="server" CssClass="info-link" onclick="lnkInfo_Click">
        <img src="images/Information_icon (2).png" alt="Information" style="width: 30px;" />
    </asp:LinkButton>--%>
                                         <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ErrorMessage="Please enter NATS Portal Enrolment ID"
                                            Display="Dynamic" SetFocusOnError="true" ControlToValidate="txt_NATS_id"></asp:RequiredFieldValidator>
                                  
                                </td>
                            </tr>
                            
                        </table>
                    </div>

                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <asp:UpdatePanel ID="Updatepanell21" runat="server">
                            <ContentTemplate>
                                <table width="100%" border="1" bordercolor="#cccccc" cellpadding="10" cellspacing="0"
                                    class="colored-table prev-appinfo-table" style="border-collapse: collapse;">
                                    <tr>
                                        <th align="left">Previous Application Information
                                        </th>
                                    </tr>
                                    <tr>
                                        <td>Have you applied earlier for any other post ?<span class="star">*</span>
                                            <asp:DropDownList ID="ddlpostapplied" runat="server" initialvalue="Select" ValidationGroup="a" aria-describedby="RequiredFieldValidator12"
                                                AutoPostBack="True" OnSelectedIndexChanged="ddlpostapplied_SelectedIndexChanged">
                                                <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="Yes" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="No" Text="No"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="ddlpostapplied"
                                                Display="Dynamic" SetFocusOnError="true" InitialValue="Select" ErrorMessage="Select option under Previous Application Information"></asp:RequiredFieldValidator>
                                            <br />
                                            <asp:Panel ID="Panel1" runat="server" Visible="false">
                                                <br />
                                                <table width="100%" border="0" cellpadding="0" cellspacing="0" class="prev-appinfo-table-inner">
                                                    <tr>
                                                        <td>Advertisement Reference No.
                                                            <asp:TextBox ID="txt_prev_advt_ref_no" runat="server"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="Enter previous advertisment reference no."
                                                                Display="Dynamic" ControlToValidate="txt_prev_advt_ref_no"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td>Post Applied for
                                                            <asp:TextBox ID="txt_prev_job_title" runat="server"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ErrorMessage="Enter previous post applied for."
                                                                Display="Dynamic" SetFocusOnError="true" ControlToValidate="txt_prev_job_title"></asp:RequiredFieldValidator>
                                                        </td>
                                                        <td></td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#cccccc" cellspacing="0" cellpadding="10" class="colored-table" style="border-collapse: collapse;">
                            <tr>
                                <th colspan="2" align="left">Apply for</th>
                            </tr>
                            <tr>
                                <td width="165" align="right" valign="middle">Advertisement No.: </td>
                                <td align="left" valign="top" class="boldmaroon">
                                    <asp:Label ID="lbl_adv_no" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="right" valign="top">Job Title : </td>
                                <td align="left" valign="top" class="boldmaroon">
                                    <asp:Label ID="lbl_job_title" runat="server"></asp:Label></td>
                            </tr>
                        </table>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <p><span class="star">*</span> denotes mandatory fields</p>
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table basic-info-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left" colspan="2">Basic Information
                                </th>
                            </tr>
                            <tr>
                                <td valign="middle" colspan="2">
                                    <label style="margin-right: 10px;" for="lblSalutation">
                                        Name in Full<span class="star">*</span></label>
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
                                    <label style="margin-right: 10px;" for="ddlfatherSalutation">
                                        Father Name<span class="star">*</span></label>
                                    <asp:DropDownList ID="ddlfatherSalutation" runat="server" Style="margin-right: 10px; width: 88px;" aria-describedby="rfvtxtFfirstName">
                                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                        <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                        <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                        <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFfirstName" runat="server" MaxLength="20" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtFfirstName" runat="server" ErrorMessage="Father first name"
                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txtFfirstName"></asp:RequiredFieldValidator>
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
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Father last name"
                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txtFlastname"></asp:RequiredFieldValidator>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtFlastname"
                                        WatermarkText="Last Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFlastname" />
                                </td>
                            </tr>

                            <tr>
                                <td width="50%" valign="middle">
                                    <label style="display: inline-block; vertical-align: middle" for="rbtnListGender">
                                        Gender<span class="star">*</span></label>
                                    <asp:RadioButtonList ID="rbtnListGender" Enabled="false" runat="server" RepeatDirection="Horizontal"
                                        OnSelectedIndexChanged="rbtnListGender_SelectedIndexChanged" AutoPostBack="True">
                                        <asp:ListItem Value="Male">Male</asp:ListItem>
                                        <asp:ListItem Value="Female">Female</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="rfvrbtnListGender" runat="server" ControlToValidate="rbtnListGender"
                                        Display="Dynamic" SetFocusOnError="true" ErrorMessage="Select gender"></asp:RequiredFieldValidator>
                                </td>
                                <td width="50%" valign="middle">Nationality
                                    <asp:Label ID="lbl_nationality" runat="server" Text="Indian" CssClass="boldmaroon"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>Email ID :
                                    <asp:Label ID="txt_emailid" runat="server"></asp:Label>
                                </td>
                                <td width="50%" valign="middle">Alternate Email ID
                                    <asp:TextBox ID="txt_alternate_emailid" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_emailid" runat="server" ControlToValidate="txt_alternate_emailid"
                                        ErrorMessage="Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                        Display="Dynamic" SetFocusOnError="true"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>Mobile No :
                                    <asp:Label ID="txt_mobile_no" runat="server"></asp:Label>
                                </td>
                                <td>Alternate Mobile No
                                    <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no"
                                        ErrorMessage="Enter valid Mobile Number" SetFocusOnError="true" ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_alternate_mobile_no" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" valign="middle">Marital Status<span class="star">*</span>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlmaritaialStatus" runat="server" AutoPostBack="True" initialvalue="Select"
                                                Style="margin-right: 10px; width: 100px;" OnSelectedIndexChanged="ddlmaritaialStatus_SelectedIndexChanged" aria-describedby="rfvddlmaritaialStatus">
                                                <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="Married" Text="Married"></asp:ListItem>
                                                <asp:ListItem Value="Unmarried" Text="Unmarried"></asp:ListItem>
                                                <asp:ListItem Value="Widower" Text="Widower"></asp:ListItem>
                                                <asp:ListItem Value="Divorcee" Text="Divorcee"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvddlmaritaialStatus" runat="server" ControlToValidate="ddlmaritaialStatus"
                                                Display="Dynamic" SetFocusOnError="true" InitialValue="Select" ErrorMessage="Select marital status"></asp:RequiredFieldValidator>
                                            <tr>
                                                <td colspan="2" style="padding: 0;">
                                                    <table cellpadding="10" cellspacing="0" width="100%">
                                                        <tr id="Husband_details" runat="server" visible="false">
                                                            <td valign="middle">
                                                                <label style="margin-right: 20px; display: inline-block; vertical-align: middle;" for="ddlHusbandSatutaion">
                                                                    Husband Name
                                                            <br />
                                                                    <span class="smltxt">(in case of married women)</span>
                                                                </label>
                                                                <asp:DropDownList ID="ddlHusbandSatutaion" runat="server" Style="margin-right: 10px; width: 88px;">
                                                                    <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                                                    <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                                                    <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                                                    <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:TextBox ID="txtHfirstName" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please enter first name"
                                                                    Display="Dynamic" SetFocusOnError="true" ControlToValidate="txtHfirstName"></asp:RequiredFieldValidator>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtHfirstName"
                                                                    WatermarkText="First Name">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                                    TargetControlID="txtHfirstName" />
                                                                <asp:TextBox ID="txtHmName" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please enter middle name"
                                                                    Display="Dynamic" SetFocusOnError="true" ControlToValidate="txtHmName"></asp:RequiredFieldValidator>
                                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtHmName"
                                                                    WatermarkText="Middle Name">
                                                                </cc1:TextBoxWatermarkExtender>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                                                    TargetControlID="txtHmName" />
                                                                <asp:TextBox ID="txtHlastNmae" runat="server" MaxLength="20" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Please enter last name"
                                                                    Display="Dynamic" SetFocusOnError="true" ControlToValidate="txtHlastNmae"></asp:RequiredFieldValidator>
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
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="rbtnListGender" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td valign="middle">State of Domicile<span class="star"></span>
                                    <asp:DropDownList ID="ddl_states" runat="server" aria-describedby="rfvddl_states">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddl_states" runat="server" ErrorMessage="Select State of Domicile"
                                        Display="Dynamic" SetFocusOnError="true" InitialValue="0" ControlToValidate="ddl_states"></asp:RequiredFieldValidator>
                                </td>

                                <td align="left" valign="top" id="tr_Test_Center" runat="server">Test Center :
                                    <asp:DropDownList ID="ddl_Test_Centre" runat="server" aria-describedby="RequiredFieldValidator8">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" InitialValue="0" ErrorMessage="Please select Test Centre"
                                        ControlToValidate="ddl_Test_Centre" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <br />
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table basic-info-table" style="border-collapse: collapse;">
                            <tr>
                                <td id="td_label1" runat="server" visible="false">
                                    <label for="txtExtraField1">
                                        <asp:Label ID="lblExtraField1" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField1" Visible="false" runat="server"></asp:TextBox>
                                </td>
                                <td id="td_label2" runat="server" visible="false">
                                    <label for="txtExtraField2">
                                        <asp:Label ID="lblExtraField2" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField2" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td id="td_label3" runat="server" visible="false">
                                    <label for="txtExtraField3">
                                        <asp:Label ID="lblExtraField3" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField3" runat="server" Visible="false"></asp:TextBox>
                                </td>
                                <td id="td_label4" runat="server" visible="false">
                                    <label for="txtExtraField4">
                                        <asp:Label ID="lblExtraField4" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField4" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr id="td_label5" runat="server" visible="false">
                                <td colspan="2">
                                    <label for="txtExtraField5">
                                        <asp:Label ID="lblExtraField5" runat="server" Visible="false"></asp:Label></label>
                                    <asp:TextBox ID="txtExtraField5" runat="server" Visible="false"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <asp:UpdatePanel ID="Updatepanell1" runat="server">
                        <ContentTemplate>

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
                                    <tr>
                                        <td valign="middle" colspan="2">
                                            <div class="flLeft">
                                                <label for="txtdob">
                                                    Date of Birth<span class="star">*</span></label>
                                                <asp:TextBox ID="txtdob" runat="server" class="width85" Enabled="false" OnTextChanged="txtdob_TextChanged"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtdob" runat="server" ErrorMessage="Date of birth"
                                                    ControlToValidate="txtdob" SetFocusOnError="true" Display="Dynamic"></asp:RequiredFieldValidator>
                                                <cc1:CalendarExtender ID="txt_job_post_date_ID" runat="server" TargetControlID="txtdob"
                                                    Format="dd/MM/yyyy">
                                                </cc1:CalendarExtender>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtdob"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                    Display="Dynamic" SetFocusOnError="true"></asp:RegularExpressionValidator>
                                                <span style="display: none" class="smltxt">(DD/MM/YYYY)</span>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr id="physicalDetails" runat="server">
                                        <td valign="top" colspan="2">
                                            <label style="display: inline-block; vertical-align: middle;">
                                                Whether Person With Disability
                                            </label>
                                            <asp:RadioButtonList ID="rbtnphysicalDetails" Enabled="false" runat="server" RepeatDirection="Horizontal"
                                                OnSelectedIndexChanged="rbtnphysicalDetails_SelectedIndexChanged" AutoPostBack="True"
                                                Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                                <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                                <asp:ListItem Value="No" Selected="True">No</asp:ListItem>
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
                                                        ControlToValidate="ddl_disabilityType" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                                </span><span>% of Disability</span><span class="star"></span> <span>
                                                    <asp:DropDownList ID="ddl_Percentage_disability" runat="server">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" InitialValue="Select" ErrorMessage="Please select Disability Percentage"
                                                        ControlToValidate="ddl_Percentage_disability" Display="Dynamic"></asp:RequiredFieldValidator>
                                                    <asp:Label ID="lblPercentageError" runat="server" Text="Please select Disability percentage"
                                                        Visible="false" Style="color: red"></asp:Label>
                                                </span>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div class="keppustgr">
                                                <ul>
                                                    <li>
                                                        <label>
                                                            Religion<span class="star">*</span></label>
                                                        <asp:DropDownList ID="ddlReligion" runat="server" class="width100">
                                                            <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                                            <asp:ListItem Value="Hindu">Hindu</asp:ListItem>
                                                            <asp:ListItem Value="Muslim">Muslim</asp:ListItem>
                                                            <asp:ListItem Value="Christian">Christian</asp:ListItem>
                                                            <asp:ListItem Value="Sikh">Sikh</asp:ListItem>
                                                            <asp:ListItem Value="Others">Others</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="RequiredddlReligion" runat="server" ControlToValidate="ddlReligion"
                                                            Display="Dynamic" SetFocusOnError="true" ErrorMessage="Select Religion" InitialValue="Select"></asp:RequiredFieldValidator>
                                                        <asp:TextBox ID="txtOtherReligion" runat="server" class="width130" MaxLength="50"
                                                            Visible="false"></asp:TextBox>
                                                    </li>
                                                    <li>
                                                        <label>
                                                            Category<span class="star">*</span></label>
                                                        <asp:DropDownList ID="ddlCategory" runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"
                                                            AutoPostBack="True">
                                                            <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                            <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                                            <asp:ListItem Value="OBC(CL)" Text="OBC(CL)"></asp:ListItem>
                                                            <asp:ListItem Value="OBC(NCL)" Text="OBC(NCL)"></asp:ListItem>
                                                            <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                                            <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                                            <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                                                            <asp:ListItem Value="SEBC" Text="SEBC"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                                                            Display="Dynamic" SetFocusOnError="true" InitialValue="Select" ErrorMessage="Select category"></asp:RequiredFieldValidator>
                                                        <div id="divNCL" runat="server" visible="false">
                                                            Non Creamy Layer Certificate :
                                                             <%--<asp:FileUpload ID="fu_NonCreamyLayer" runat="server" />
                                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server"
                                                            ErrorMessage=" Non Creamy Layer Certificate" Display="Dynamic" ControlToValidate="fu_NonCreamyLayer"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                        <div class="outsiderngmargins">
                                                            <div class="accordian-content" style="border: 0; padding: 0;">
                                                                <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                                                                    class="colored-table" style="border-collapse: collapse;">
                                                                    <tr>
                                                                        <th align="left">Eligibility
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
                                                    </li>
                                                    <li>&nbsp;&nbsp;&nbsp;&nbsp;
                                                        <strong>Exam Fee </strong>&nbsp;&nbsp;
                                                            <asp:Label ID="lblExamFee" runat="server"></asp:Label>
                                                        <asp:HiddenField ID="hfExamFee" runat="server" />
                                                    </li>
                                                </ul>
                                            </div>
                                            <div class="clear">
                                            </div>
                                        </td>
                                    </tr>
                                    <asp:UpdatePanel ID="up1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <tr>
                                                <td colspan="2" valign="top" id="td_AFC" runat="server">Are you an AFC (Children of Armed forces personnel)
                                                    <%--OnCheckedChanged="chkAFC_CheckedChanged" AutoPostBack="true"--%>
                                                     <asp:RadioButtonList ID="rtbnAFC" Enabled="true" runat="server" RepeatDirection="Horizontal"
                                                OnSelectedIndexChanged="rtbnAFC_SelectedIndexChanged" AutoPostBack="True"
                                                Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                                <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                                <asp:ListItem Value="No" Selected="True">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                                    <%--<asp:CheckBox ID="chkAFC" runat="server"
                                                        Style="display: inline-block; vertical-align: top; margin-right: 10px;" />--%>
                                                    <div id="div_afc" runat="server" style="vertical-align: top;" visible="false">
                                                        Service certificate of parent 
                                                         <asp:FileUpload ID="fu_AFC" runat="server" />
                                                        <asp:RequiredFieldValidator ID="reqmdlempid" runat="server"
                                                            ErrorMessage="service certificate of parent" Display="Dynamic" SetFocusOnError="true" ControlToValidate="fu_AFC"></asp:RequiredFieldValidator>
                                                    </div>
                                                </td>
                                                 <td colspan="2" valign="top" id="td_ex" runat="server">Are you an Ex Service man
                                                    <%--OnCheckedChanged="chkAFC_CheckedChanged" AutoPostBack="true"--%>
                                                     <asp:RadioButtonList ID="rbtn_exserviceman" Enabled="true" runat="server" RepeatDirection="Horizontal"
                                                OnSelectedIndexChanged="rtbnAFC_SelectedIndexChanged" AutoPostBack="True"
                                                Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                                <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                                <asp:ListItem Value="No" Selected="True">No</asp:ListItem>
                                            </asp:RadioButtonList>                                                   
                                                </td>
                                            </tr>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <tr>
                                        <td valign="middle">Age Relaxation Sought <span class="boldmaroon">
                                            <asp:Label ID="lbl_age_relaxation" runat="server">0</asp:Label>
                                        </span>
                                        </td>
                                    </tr>

                                </table>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table" style="border-collapse: collapse;">
                            <tr>
                                <th align="left">Correspondence Address
                                </th>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                        Line 1<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_line1" Width="60%" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter address for Line 1"
                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txt_line1"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                        Line 2<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_line2" Width="60%" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter address for Line 2"
                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txt_line2"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                        Line 3</label>
                                    <asp:TextBox ID="txt_line3" Width="60%" runat="server"></asp:TextBox>
                                </td>
                            </tr>

                            <asp:UpdatePanel ID="upstate" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <tr>
                                        <td>
                                            <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                                State<span class="star">*</span></label>
                                            <asp:DropDownList ID="ddl_State" runat="server" Width="60%" OnSelectedIndexChanged="ddl_State_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="ddl_State"
                                                Display="Dynamic" SetFocusOnError="true" ErrorMessage="Select State" InitialText="Select State"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                                City<span class="star">*</span></label>
                                            <asp:DropDownList ID="ddl_City" runat="server" Width="60%">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="ddl_City"
                                                Display="Dynamic" SetFocusOnError="true" ErrorMessage="Select City" InitialText="Select City"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <tr>
                                <td>
                                    <label style="display: inline-block; width: 10%; margin-right: 10px;">
                                        Pin Code<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_pin_code" Width="60%" runat="server" MaxLength="6"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Please enter Pin Code"
                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txt_pin_code"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revtxt_pin_code" runat="server" ControlToValidate="txt_pin_code"
                                        ErrorMessage="Enter valid pin code" ValidationExpression="[0-9]{6}"></asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_pin_code" />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="false"
                        ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                    <div>
                        <asp:Button ID="btnSubmit" Text="Next" runat="server" OnClick="btnSubmit_Click1"
                            CssClass="button" />
                        <asp:HiddenField ID="hf_age_max" runat="server" />
                        <asp:HiddenField ID="hf_rex" runat="server" />
                        <asp:HiddenField ID="hfPhysicalDisable" runat="server" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
