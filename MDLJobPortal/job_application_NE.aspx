    <%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/User.master" CodeFile="job_application_NE.aspx.cs" Inherits="MDLJobPortal2016_job_application_NE" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="HTMLEditor" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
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



            $('.AppStart').datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1960:2050',
                dateFormat: 'dd/mm/yy'
            });

            <%--  var AppEnd = $('#<%= txtAppEndDuration.ClientID %>');--%>
            $('.AppEnd').datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1960:2050',
                dateFormat: 'dd/mm/yy'
            });

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);

            function EndRequestHandler(sender, args) {

            <%--  var AppStart = $('#<%= txtAppStartDuration.ClientID %>');--%>
                $('.AppStart').datepicker({
                    changeMonth: true,
                    changeYear: true,
                    maxDate: '0',
                    yearRange: '1960:2050',
                    dateFormat: 'dd/mm/yy'
                });

            <%--  var AppEnd = $('#<%= txtAppEndDuration.ClientID %>');--%>
                $('.AppEnd').datepicker({
                    changeMonth: true,
                    changeYear: true,
                    maxDate: '0',
                    yearRange: '1960:2050',
                    dateFormat: 'dd/mm/yy'
                });
            }
 

             
        });
    </script>
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III- 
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

            $('.gvdate').datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1960:2050'
            });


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
            <h2 class="title-grids">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </h2>
            <div class="tab-content">
                <ul class="tab-list">
                    <li class="active"><a href="javascript:void(0)" aria-current="page">Personal Information</a></li>
                    <li id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational Qualification</a></li>
                    <li id="liWE" runat="server"><a id="ancWE" runat="server">Work Experience</a></li>
                    <li id="liancDUP" runat="server"><a id="ancDUP" runat="server">Document Upload</a></li>

                    <li id="liParentI" runat="server"><a id="ancParentI" runat="server">Parent Information</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages" >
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
                                <td align="right" width="13%">Education Qualification :
                                </td>
                                <td>
                                    <asp:Label ID="lbl_Mandatary_Education" runat="server" Visible="false" />
                                    <asp:Label ID="fio_lbl_degree" runat="server" />
                                    <asp:Label ID="fio_lbl_Job_desc" Visible="false" runat="server" Width="400px" Style="text-align: justify;"></asp:Label>
                                </td>
                                <td align="right" width="10%">Categories :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_categories" runat="server" />
                                    <br />
                                    <asp:Label ID="lblExclusivePwd" runat="server" Visible="false" />
                                </td>
                            </tr>
                            <%--  <tr>
                                <td width="11%" align="center">Education Qualification :
                                </td>
                                <td>
                                    <asp:Label ID="fio_lbl_degree" runat="server" />
                                </td>
                            </tr>--%>
                        </table>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <%-- <asp:UpdatePanel ID="Updatepanell1" runat="server">
                            <ContentTemplate>--%>
                        <table id="tbl_previous_app" runat="server" visible="false" width="100%" border="1"
                            bordercolor="#cccccc" cellpadding="10" cellspacing="0" class="colored-table prev-appinfo-table"
                            style="border-collapse: collapse;">
                            <tr>
                                <th align="left">Previous Application Information
                                </th>
                            </tr>
                            <tr>
                                <td>Have you applied earlier for any other post ?<span class="star">*</span>
                                    <asp:DropDownList ID="ddlpostapplied" runat="server" InitialValue="Select" ValidationGroup="a"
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
                                                    <asp:TextBox ID="txt_prev_advt_ref_no" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="Enter previous advertisment reference no."
                                                        Display="Dynamic" ControlToValidate="txt_prev_advt_ref_no" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                </td>
                                                <td>Post Applied for
                                                    <asp:TextBox ID="txt_prev_job_title" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ErrorMessage="Enter previous post applied for."
                                                        Display="Dynamic" ControlToValidate="txt_prev_job_title" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                                </td>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                        <%--                         </ContentTemplate>
                        </asp:UpdatePanel>--%>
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
                                    <label style="margin-right: 10px;">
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
                                    <label style="margin-right: 10px;" id="lblFatherName">
                                        Father Name<span class="star">*</span></label>
										<div role="group" aria-labelledby="lblFatherName" style="margin-top:5px;">
										<div style="display:inline-block; margin-right:10px;">
								<label for="ddlfatherSalutation">Salutation</label>
                                    <asp:DropDownList ID="ddlfatherSalutation" runat="server" Style="margin-right: 10px; width: 12%;">
                                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                        <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                        <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                        <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                    </asp:DropDownList>
									</div>
									<div style="display:inline-block; margin-right:10px;">
									<label for="txtFfirstName">First Name</label>
                                    <asp:TextBox ID="txtFfirstName" runat="server" MaxLength="100" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtFfirstName" runat="server" ErrorMessage="Father first name"
                                        Display="Dynamic" ControlToValidate="txtFfirstName" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtFfirstName"
                                        WatermarkText="First Name">
                                    </cc1:TextBoxWatermarkExtender>									
										</div>
										
										<div style="display:inline-block; margin-right:10px;">
									<label for="txtFmiddleName">Middle Name</label>
                                    <asp:TextBox ID="txtFmiddleName" runat="server" MaxLength="100" class="width170"
                                        onkeyup="ValidateInput(this);" Style="margin-right: 10px;"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtFmiddleName"
                                        WatermarkText="Middle Name">
                                    </cc1:TextBoxWatermarkExtender>
										</div>
										
										<div style="display:inline-block; margin-right:10px;">
										<label for="txtFlastname">Last Name</label>
                                    <asp:TextBox ID="txtFlastname" runat="server" MaxLength="100" class="width170" onkeyup="ValidateInput(this);"
                                        Style="margin-right: 10px;"></asp:TextBox>
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtFlastname"
                                        WatermarkText="Last Name">
                                    </cc1:TextBoxWatermarkExtender>
									</div>
									</div>
                                </td>
                            </tr>
                            <tr>
                                <td width="50%" valign="middle">Marital Status<span class="star">*</span>
                                    <%--  <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>--%>
                                    <asp:DropDownList ID="ddlmaritaialStatus" runat="server" AutoPostBack="True" InitialValue="Select"
                                        OnSelectedIndexChanged="ddlmaritaialStatus_SelectedIndexChanged">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="Married" Text="Married"></asp:ListItem>
                                        <asp:ListItem Value="Unmarried" Text="Unmarried"></asp:ListItem>
                                        <asp:ListItem Value="Widower" Text="Widower"></asp:ListItem>
                                        <asp:ListItem Value="Divorcee" Text="Divorcee"></asp:ListItem>
                                    </asp:DropDownList><br/>
                                    <asp:RequiredFieldValidator ID="rfvddlmaritaialStatus" runat="server" ControlToValidate="ddlmaritaialStatus"
                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select marital status" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <%--         </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="rbtnListGender" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                                <td width="50%" valign="middle">
                                    <label style="display: inline-block; vertical-align: middle">
                                        Gender</label>
                                    <%--    <asp:UpdatePanel ID="UpdatePanel1" runat="server" Style="display: inline-block; vertical-align: middle;">
                                        <ContentTemplate>--%>
                                    <asp:RadioButtonList ID="rbtnListGender" Enabled="false" runat="server" RepeatDirection="Horizontal"
                                        OnSelectedIndexChanged="rbtnListGender_SelectedIndexChanged" AutoPostBack="True">
                                        <asp:ListItem Value="Male">Male</asp:ListItem>
                                        <asp:ListItem Value="Female">Female</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="rfvrbtnListGender" runat="server" ControlToValidate="rbtnListGender"
                                        Display="Dynamic" ErrorMessage="Select gender" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <%--                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlmaritaialStatus" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="padding: 0;">
                                    <%-- <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>--%>
                                    <table cellpadding="10" cellspacing="0" width="100%">
                                        <tr id="Husband_details" runat="server" visible="false">
                                            <td valign="middle">
                                                <label style="margin-right: 20px; display: inline-block; vertical-align: middle;">
                                                    Husband Name
                                                    <br />
                                                </label>
                                                <asp:DropDownList ID="ddlHusbandSatutaion" runat="server" Style="margin-right: 10px;">
                                                    <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                                    <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                                    <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                                    <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                                    <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:TextBox ID="txtHfirstName" runat="server" MaxLength="100" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtHfirstName"
                                                    WatermarkText="First Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:TextBox ID="txtHmName" runat="server" MaxLength="100" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server" TargetControlID="txtHmName"
                                                    WatermarkText="Middle Name">
                                                </cc1:TextBoxWatermarkExtender>
                                                <asp:TextBox ID="txtHlastNmae" runat="server" MaxLength="100" class="width170" Style="margin-right: 10px;"></asp:TextBox>
                                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server" TargetControlID="txtHlastNmae"
                                                    WatermarkText="Last Name">
                                                </cc1:TextBoxWatermarkExtender>
                                            </td>
                                        </tr>
                                    </table>
                                    <%--           </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlmaritaialStatus" EventName="SelectedIndexChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="rbtnListGender" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                            </tr>
                            <tr>
                                <td>Email ID :
                                    <asp:Label ID="txt_emailid" runat="server"></asp:Label>
                                </td>
                                <td>Alternate Email ID :
                                    <asp:TextBox ID="txt_alternate_emailid" runat="server" aria-describedby="rev_txt_alternate_emailid"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="rev_txt_alternate_emailid" runat="server" ControlToValidate="txt_alternate_emailid"
                                        ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                        Display="Dynamic" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error :Invalid Alternate Email ID</asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>Mobile No
                                    <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10" aria-describedby="rev_txt_mobile_no"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="rev_txt_mobile_no" runat="server" ControlToValidate="txt_mobile_no"
                                        ErrorMessage="Enter valid Mobile Number" ValidationExpression="[0-9]{10}" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Invalid Mobile No.</asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_mobile_no" />
                                </td>
                                <td>Alternate Mobile No
                                    <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10" aria-describedby="rev_txt_alternate_mobile_no"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="rev_txt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no"
                                        ErrorMessage="Enter valid Mobile Number" ValidationExpression="[0-9]{10}" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Invalid Alternate Mobile No.</asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_alternate_mobile_no" />
                                </td>
                            </tr>
                            <tr>
                                <td valign="middle">Nationality<span class="star">*</span>
                                    <asp:Label ID="lbl_nationality" runat="server" Text="Indian" CssClass="boldmaroon"></asp:Label>
                                </td>
                                <td valign="middle">State of Domicile<span class="star">*</span>
                                    <asp:DropDownList ID="ddl_states" runat="server" aria-describedby="rfvddl_states">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddl_states" runat="server" ErrorMessage="Select State of Domicile"
                                        Display="Dynamic" InitialValue="0" ControlToValidate="ddl_states" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">Employment Exchange No.
                                    <asp:TextBox ID="txtEmployementExchangeNo" class="width130" MaxLength="20" runat="server"></asp:TextBox>
                                    <span class="smltxt">(if applicable)</span>
                                </td>
                                <td id="tr_Test_Center" runat="server">Test Center <span class="star">*</span>
                                    <asp:DropDownList ID="ddl_Test_Centre" runat="server" aria-describedby="RequiredFieldValidator10"> 
                                    </asp:DropDownList>
                                       <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Select Test Center"
                                        Display="Dynamic" InitialValue="0" ControlToValidate="ddl_Test_Centre" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                </td>
                                <td align="left" valign="top" runat="server" id="td_gateReg" visible="false">
                                    <asp:Label ID="lbl_Gate_reg" Text="GATE Registration No.:" runat="server" Font-Bold="true"
                                        ForeColor="Red" /><br />
                                    (eg. ME12345678900)
                                    <!--(Please enter registration number of the year whose GATE Score is higher)-->
                                    <asp:TextBox ID="txtGatereg" class="width130" MaxLength="13" runat="server" aria-describedby="RequiredFieldValidator11"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Please enter 13 digit GATE Registration Number"
                                        Display="Dynamic" ControlToValidate="txtGatereg" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ErrorMessage="Input to be alphanumeric of 13 characters for GATE Registration Number"
                                        ControlToValidate="txtGatereg" ValidationExpression="^.{13,13}$" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Invalid Input</asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr id="trESic" runat="server" visible="false">
                                <td valign="top">ESIC No.
                                    <asp:TextBox ID="txtESIC" class="width130" MaxLength="20" runat="server"></asp:TextBox>
                                    <span class="smltxt"></span>
                                </td>
                            </tr>
                        </table>
                        <div class="diffuserlook" id="divExtraField" runat="server" visible="false">
                            <ul>
                                <li>
                                    <asp:Label ID="lblExtraField1" runat="server" Visible="false"></asp:Label>
                                    <asp:TextBox ID="txtExtraField1" Visible="false" runat="server" aria-describedby="RequiredFieldValidator2"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="This field is mandatory"
                                        Display="Dynamic" ControlToValidate="txtExtraField1"></asp:RequiredFieldValidator>

                                </li>
                                <li>
                                    <asp:Label ID="lblExtraField2" runat="server" Visible="false"></asp:Label>
                                    <asp:TextBox ID="txtExtraField2" runat="server" Visible="false" aria-describedby="RequiredFieldValidator3"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="This field is mandatory"
                                        Display="Dynamic" ControlToValidate="txtExtraField2"></asp:RequiredFieldValidator>
                                </li>

                                <li>
                                    <asp:Label ID="lblExtraField3" runat="server" Visible="false"></asp:Label>
                                    <asp:TextBox ID="txtExtraField3" runat="server" Visible="false" aria-describedby="RequiredFieldValidator4"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="This field is mandatory"
                                        Display="Dynamic" ControlToValidate="txtExtraField3"></asp:RequiredFieldValidator>
                                </li>
                                <li>
                                    <asp:Label ID="lblExtraField4" runat="server" Visible="false"></asp:Label>
                                    <asp:TextBox ID="txtExtraField4" runat="server" Visible="false" aria-describedby="RequiredFieldValidator5"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="This field is mandatory"
                                        Display="Dynamic" ControlToValidate="txtExtraField4"></asp:RequiredFieldValidator>
                                </li>
                                <li>
                                    <asp:Label ID="lblExtraField5" runat="server" Visible="false"></asp:Label>
                                    <asp:TextBox ID="txtExtraField5" runat="server" Visible="false" aria-describedby="RequiredFieldValidator6"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="This field is mandatory"
                                        Display="Dynamic" ControlToValidate="txtExtraField5"></asp:RequiredFieldValidator>
                                </li>
                            </ul>
                        </div>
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
                                </strong>
                                </th>
                            </tr>
                            <tr style="display: none;">
                                <td valign="middle">
                                    <div class="flLeft">
                                        <label for="txtdob">
                                            Date of Birth<span class="star">*</span></label>
                                        <asp:TextBox ID="txtdob" runat="server" class="width85" OnTextChanged="txtdob_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtdob" runat="server" ErrorMessage="Date of birth"
                                            ControlToValidate="txtdob" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                        <cc1:CalendarExtender ID="txt_job_post_date_ID" runat="server" TargetControlID="txtdob"
                                            Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtdob"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </div>
                                </td>
                            </tr>


                            <tr id="physicalDetails" runat="server">
                                <td valign="top" colspan="2">
                                    <label style="display: inline-block; vertical-align: middle; margin-right: 10px">
                                        Whether Person With Disability
                                    </label>
                                    <%-- <asp:UpdatePanel ID="UpdatePanel15" runat="server" Style="display: inline-block; vertical-align: middle;">
                                        <ContentTemplate>--%>
                                    <asp:RadioButtonList ID="rbtnphysicalDetails" runat="server" Enabled="false" RepeatDirection="Horizontal"
                                        OnSelectedIndexChanged="rbtnphysicalDetails_SelectedIndexChanged" AutoPostBack="True"
                                        Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                        <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                        <asp:ListItem Value="No">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <div id="PhysicalDetail" runat="server" visible="false" style="display: inline-block; vertical-align: middle;">
                                        <span>Disability Type</span> <span>
                                            <asp:DropDownList ID="ddl_disabilityType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_disabilityType_SelectedIndexChanged">
                                                <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                <asp:ListItem Value="VH" Text="VH"></asp:ListItem>
                                                <asp:ListItem Value="HH" Text="HH"></asp:ListItem>
                                                <asp:ListItem Value="OH" Text="OH"></asp:ListItem>
                                                <asp:ListItem Value="IA" Text="IA"></asp:ListItem>
                                                <asp:ListItem Value="MD" Text="MD"></asp:ListItem>
                                            </asp:DropDownList>
                                        </span><span>% of Disability</span> <span>
                                            <asp:DropDownList ID="ddl_Percentage_disability" runat="server">
                                            </asp:DropDownList>
                                        </span>
                                    </div>
                                    <%--          </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="rbtnphysicalDetails" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </td>
                            </tr>
                            <tr id="tr_scribe" runat="server" visible="false">
                                <td valign="top" colspan="2">
                                    <label style="display: inline-block; vertical-align: middle; margin-right: 10px">
                                        Do you require scribe in case of PWD candidates
                                    </label>
                                      <asp:RadioButtonList ID="rbtn_Scribe" runat="server" RepeatDirection="Horizontal"
                                        Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                        <asp:ListItem Value="N">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                      <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Please Select Yes / No type"
                                            ControlToValidate="rbtn_Scribe" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>

                                </td>
                            </tr>

                        </table>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                                    class="colored-table" style="border-collapse: collapse;">
                                    <tr id="serviceMan" runat="server">
                                        <td valign="top" colspan="2">
                                            <label style="display: inline-block; vertical-align: middle; margin-right: 10px;">
                                                Are you an Ex-serviceman (Army/ Navy/ Airforce)
                                            </label>

                                            <asp:CheckBox ID="chkExServiceman" runat="server" AutoPostBack="True" OnCheckedChanged="chkExServiceman_CheckedChanged" />
                                            &nbsp;&nbsp;
                                  <%--  <div style="display: inline-block; vertical-align: top;">--%>
                                            <asp:TextBox ID="txtexserviceman" runat="server" CssClass="width130" AutoPostBack="True"
                                                MaxLength="2" OnTextChanged="chkExServiceman_CheckedChanged" Text="0" Visible="false"></asp:TextBox>
                                            <asp:Label ID="lbl_ex_years" runat="server" Visible="false" Text="In Year"></asp:Label>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server" TargetControlID="txtexserviceman"
                                                WatermarkText="Experience In Defence(Years)">
                                            </cc1:TextBoxWatermarkExtender>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Ex-Serviceman Service"
                                                Display="Dynamic" ControlToValidate="txtexserviceman">*</asp:RequiredFieldValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txtexserviceman">
                                            </cc1:FilteredTextBoxExtender>
                                            <div id="ex_ServicemenType" runat="server" visible="false">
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
                                                    Date of Retierment</label>
                                                <span>
                                                    <asp:TextBox ID="txt_date_last_year_service" runat="server" onkeyup="validCal(this)" autocomplete="off"> </asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_date_last_year_service" runat="server" ErrorMessage="Select Date of last year service"
                                                        ControlToValidate="txt_date_last_year_service"></asp:RequiredFieldValidator>

                                                </span>
                                            </div>
                                            <%-- </div>--%>
                                        </td>
                                    </tr>
                                    <%------%>
                                </table>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="chkExServiceman" EventName="CheckedChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                       <asp:UpdatePanel ID="UpdatePanel1" runat="server"  UpdateMode="Conditional">
                            <ContentTemplate>
                                <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                                    class="colored-table" style="border-collapse: collapse;">
                                    <tr>
                                        <td valign="top" colspan="2">

                                            <label style="display: inline-block; vertical-align: middle; margin-right: 10px;">
                                                Have you worked in Shipbuilding Industry
                                            </label>
                                            <asp:RadioButtonList ID="rbtn_Shipbuilding" runat="server" RepeatDirection="Horizontal"
                                                OnSelectedIndexChanged="rbtn_Shipbuilding_SelectedIndexChanged" AutoPostBack="True"
                                                Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                <asp:ListItem Value="N">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                          
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Please select Yes / No type."
                                                Display="Dynamic" SetFocusOnError="true" ControlToValidate="rbtn_Shipbuilding" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr runat="server" id="tr_MDL_Employee" visible="false">
                                        <td colspan="2" valign="top">
                                            <label style="display: inline-block; vertical-align: middle; margin-right: 10px;">
                                                Are you an employee of MDL
                                            </label>
                                            <asp:CheckBox ID="chkMDL" runat="server" AutoPostBack="true" OnCheckedChanged="chkMDL_CheckedChanged"
                                                Style="display: inline-block; vertical-align: top; margin-right: 10px;" />
                                            <div style="display: none; vertical-align: top;">
                                                <asp:Label ID="lblmdlempid" runat="server" Visible="false" Text="Employee No">Employee No:</asp:Label>
                                                <asp:TextBox ID="txtmdlempid" runat="server" CssClass="width130" AutoPostBack="True"
                                                    MaxLength="6" Text="0" Visible="false"></asp:TextBox>
                                                <asp:RequiredFieldValidator Enabled="false" Visible="false" ID="reqmdlempid" runat="server"
                                                    ErrorMessage="Employee No" Display="Dynamic" ControlToValidate="txtmdlempid"></asp:RequiredFieldValidator>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                          
                        <%------%>
                       <%-- <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>--%>
                                <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                                    class="colored-table" style="border-collapse: collapse;">
                                    <tr id="tr_action" runat="server" visible="false">
                                        <td valign="top" colspan="2">
                                            <%-- added by rohit 23-02-2023--%>
                                             <label style="display: inline-block; vertical-align: middle; margin-right: 10px;">Whether any disciplinary action/ court/criminal/police case was initiated/registered against you </label>
                                           <%-- added by rohit 23-02-2023--%>

                                           <%-- <label style="display: inline-block; vertical-align: middle; margin-right: 10px;">Whether any disciplinary action was initiated against you </label>--%>
                                            <asp:RadioButtonList ID="rbtn_disciplianry" runat="server" RepeatDirection="Horizontal"
                                                AutoPostBack="true" OnSelectedIndexChanged="rbtn_disciplianry_SelectedIndexChanged" Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="rfv_rbtn_disciplianry" runat="server" ErrorMessage="Please select disciplinary option"
                                                Display="Dynamic" SetFocusOnError="true" ControlToValidate="rbtn_disciplianry"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" id="tr_disciplianryDetail" runat="server" visible="false" colspan="2"><strong>Enter Disciplinary Action Details :</strong>
                                            <asp:TextBox ID="txt_disciplianryDetail" runat="server" TextMode="MultiLine" Width="450px"> </asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_disciplianryDetail" runat="server" ErrorMessage="Please enter disciplinary detail"
                                                Display="Dynamic" ControlToValidate="txt_disciplianryDetail"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" valign="top">
                                            <label style="display: inline-block; vertical-align: middle; margin-right: 10px;">
                                                Do you process a Driving License
                                            </label>
                                            <asp:RadioButtonList ID="rbtn_DrivingLicense" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbtn_DrivingLicense_SelectedIndexChanged" Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                    <tr id="tr_driving_Lincence_Details" runat="server" visible="false">
                                        <td colspan="2" valign="top">
                                            <asp:Label ID="lbldrivingType" Font-Bold="true" runat="server" Text="Driving License Type :" Visible="false"></asp:Label>
                                            <asp:DropDownList ID="ddlDrivingLicense" runat="server" Visible="false">
                                                <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="HMV" Text="HMV"></asp:ListItem>
                                                <asp:ListItem Value="LMV" Text="LMV"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvddlDrivingLicense" runat="server" ErrorMessage="Select Driving License Type"
                                                InitialValue="Select" Display="Dynamic" 
                                                ControlToValidate="ddlDrivingLicense" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                            <asp:Label ID="lblDrivingLicenseNumber" Font-Bold="true" runat="server" Text=" Driving License Number :" Visible="false"></asp:Label>

                                            <asp:TextBox ID="txt_DrivingLicenseNumber" runat="server" MaxLength="20"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_DrivingLicenseNumber" runat="server" ErrorMessage="Enter Driving License Number"
                                                ControlToValidate="txt_DrivingLicenseNumber" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" valign="top">
                                            <label style="display: inline-block; vertical-align: middle; margin-right: 10px;">
                                                Whether ex-MDL Apprentice
                                            </label>
                                            <asp:RadioButtonList ID="rbtnApprentice" runat="server" AutoPostBack="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtnApprentice_SelectedIndexChanged" Style="display: inline-block; vertical-align: middle; margin-right: 20px">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Selected="True" Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="rfvrbtnApprentice" runat="server" ErrorMessage="Please select ex-MDL Apprentice option"
                                                Display="Dynamic" SetFocusOnError="true" ControlToValidate="rbtnApprentice" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtAppStartDuration" runat="server" CssClass="AppStart" placeholder="Start Duration" autocomplete="off" class="width85" OnTextChanged="txtStartDuration_TextChanged" AutoPostBack="true" onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtStartDuration" runat="server" ControlToValidate="txtAppStartDuration"
                                                ErrorMessage="Please Enter Start Duration of Apprentice" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="rev_txtStartDuration" runat="server" ControlToValidate="txtAppStartDuration"
                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Date format in DD/MM/YYYY</asp:RegularExpressionValidator>

                                            <asp:TextBox ID="txtAppEndDuration" runat="server" CssClass="AppEnd" placeholder="End Duration" autocomplete="off" class="width85" AutoPostBack="true" onkeyup="validCal(this)" OnTextChanged="txtEndDuration_TextChanged"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtAppEndDuration"
                                                ErrorMessage="Please Enter End Duration of Apprentice" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtAppEndDuration"
                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : Date format in DD/MM/YYYY</asp:RegularExpressionValidator>
                                            <asp:TextBox ID="txt_Apprentice" runat="server" CssClass="width130" AutoPostBack="True" Enabled="false"
                                                MaxLength="2" Text="0" Visible="false" OnTextChanged="txt_Apprentice_TextChanged"></asp:TextBox>


                                        </td>
                                    </tr>
                                </table>
                           <%-- </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="rbtn_disciplianry" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="rbtn_DrivingLicense" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>--%>
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                            class="colored-table" style="border-collapse: collapse;">
                            <tr>
                                <td valign="middle" colspan="2">
                                    <ul class="dpskppsr">
                                        <li>
                                            <label for="UpdatePanel4">
                                                Religion<span class="star">*</span></label>
                                            <%-- <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                                <ContentTemplate>--%>
                                            <asp:DropDownList ID="ddlReligion" runat="server" class="width100" OnSelectedIndexChanged="ddlReligion_SelectedIndexChanged">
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
                                            <%--           </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger EventName="SelectedIndexChanged" ControlID="ddlReligion" />
                                                </Triggers>
                                            </asp:UpdatePanel>--%>
                                        </li>
                                        <li id="li_cast" runat="server" visible="false">
                                            <label for="UpdatePanel6">
                                                Caste<span class="star">*</span></label>
                                            <%--   <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                                <ContentTemplate>--%>
                                            <asp:DropDownList ID="ddlCaste" runat="server" class="width100">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredddlCaste" runat="server" ControlToValidate="ddlCaste"
                                                Display="Dynamic" SetFocusOnError="true" ErrorMessage="Select Caste" InitialValue="Select" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                            <%--      </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger EventName="SelectedIndexChanged" ControlID="ddlCaste" />
                                                </Triggers>
                                            </asp:UpdatePanel>--%>
                                        </li>
                                        <li>
                                            <label for="UpdatePanel5">
                                                Category<span class="star">*</span></label>
                                            <%--      <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                <ContentTemplate>--%>
                                            <asp:DropDownList ID="ddlCategory" runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"
                                                AutoPostBack="True">
                                                <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                                <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                                                <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                                <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                                <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                            <br />
                                            <%--               </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="ddlCategory" EventName="SelectedIndexChanged" />
                                                </Triggers>
                                            </asp:UpdatePanel>--%>
                                        </li>
                                         <div id="hideOET" runat="server" visible="false"> <li>
                                            <label class="UpdatePanel5">
                                                Online Exam Training -YES/NO<span class="star">*</span></label>
                                            <%--         <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                <ContentTemplate>--%>


                                              <asp:DropDownList ID="ddlOET" runat="server" >
                                                <asp:ListItem Text="0" Value="Select"></asp:ListItem>
                                                <asp:ListItem Value="YES" Text="YES"></asp:ListItem>
                                                <asp:ListItem Value="NO" Text="NO"></asp:ListItem>
                                                
                                            </asp:DropDownList>
                                         <%--  <asp:TextBox ID="txtOET" MaxLength="3" runat="server"></asp:TextBox>--%>
                                            <br />
                                            <br />
                                            <%--               </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="ddlCategory" EventName="SelectedIndexChanged" />
                                                </Triggers>
                                            </asp:UpdatePanel>--%>
                                        </li> </div>
                                    </ul>
                                    <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                                        Display="Dynamic" InitialValue="Select" ErrorMessage="Select category" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                                        <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                                            class="colored-table" style="border-collapse: collapse;">
                                            <tr>
                                                <th align="left">Eligibility
                                                </th>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label for="lblPostEligibility">
                                                        <%--  <asp:Label ID="lblPostEligibility" Width="60%" runat="server"></asp:Label> --%>
                                                        <asp:Label ID="lbl_age_category" runat="server" class="boldmaroon"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lbl_job_post_for" runat="server" class="boldmaroon"></asp:Label>
                                                        
                                                    </label>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </td>
                            </tr>
                            <tr runat="server" id="tr_lbl_age_relaxation" visible="false">
                                <td colspan="2" valign="middle">Age Relaxation Sought <span class="boldmaroon">
                                    <asp:Label ID="lbl_age_relaxation" runat="server">0</asp:Label>
                                </span>
                                </td>
                            </tr>
							
							<tr runat="server" id="tr_Eligible" visible="false">
								<td colspan="2" valign="middle">
									<span class="boldmaroon">
									<asp:Label ID="Eligible11" runat="server">0</asp:Label>
								</span>
								</td>
							</tr>
                        </table>

                                </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="rbtn_Shipbuilding" EventName="SelectedIndexChanged" />
                                  <asp:AsyncPostBackTrigger ControlID="rbtn_disciplianry" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="rbtn_DrivingLicense" EventName="SelectedIndexChanged" />
                               
                            </Triggers>
                    </asp:UpdatePanel>
                    </div>
                    <%--   <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">--%>
                    <table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
                        class="colored-table" style="border-collapse: collapse;">
                      <tr>
                            <label for="addrssCheck" >
                                if Correspondence Address and Permanent Address is same check it
                                <asp:CheckBox  runat="server"  ID="addrssCheck"  AutoPostBack="true"  OnCheckedChanged  ="addrssCheck_CheckedChanged"  />
                            </label>
                        </tr>
                        <tr>
                            <th align="left">Correspondence Address
                            </th>
                            <th align="right">Permanent Address
                            </th>
                        </tr>
                      
                        <tr>
                            <td>
                                <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_line1">
                                    Line 1 <span class="star">*</span></label>
                                <asp:TextBox ID="txt_line1" Width="30%" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_line1" runat="server" ErrorMessage="Please enter address for Line 1"
                                    Display="Dynamic" ControlToValidate="txt_line1" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                             
                            </td>
                            <td>
                             <%--      added by rohit--%>
                                      <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_pline1">
                                    Line 1 <span class="star">*</span></label>
                                <asp:TextBox ID="txt_pline1" Width="30%" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ErrorMessage="Please enter address for Line 1"
                                    Display="Dynamic" ControlToValidate="txt_line1" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                            </td>
                            
                        </tr>
                        <tr>
                            <td>
                                <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_line2">
                                    Line 2 <span class="star">*</span></label>
                                <asp:TextBox ID="txt_line2" Width="30%" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_line2" runat="server" ErrorMessage="Please enter address for Line 2"
                                    Display="Dynamic" ControlToValidate="txt_line2" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>

                              

                            </td>
                            <td>
                                  <%--                                added by rohit--%>

                                <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_pline2">
                                    Line 2 <span class="star">*</span></label>
                                <asp:TextBox ID="txt_pline2" Width="30%" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ErrorMessage="Please enter address for Line 2"
                                    Display="Dynamic" ControlToValidate="txt_line2" setfocusonerror="true" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-circle"></i> Error : This is a required field</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_line3">
                                    Line 3</label>
                                <asp:TextBox ID="txt_line3" Width="30%" runat="server"></asp:TextBox>


                            </td>
                            <td>
                                
                                                                <%--                                added by rohit--%>

                                    <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_pline3">
                                    Line 3</label>
                                <asp:TextBox ID="txt_pline3" Width="30%" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label style="display: inline-block; width: 10%; margin-right: 10px;" for="ddl_State">
                                    State</label>
                                <%--<asp:TextBox ID="txt_state" Width="60%" runat="server"></asp:TextBox>--%>
                                <asp:DropDownList ID="ddl_State" runat="server" Width="30%" OnSelectedIndexChanged="ddl_State_SelectedIndexChanged"
                                    AutoPostBack="true">
                                </asp:DropDownList>

                           
                            </td>
                            <td>
                                     
                                                                <%--                                added by rohit--%>
                                  <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_state">
                                    State</label>
                                <%--<asp:TextBox ID="txt_state" Width="60%" runat="server"></asp:TextBox>--%>
                                <asp:DropDownList ID="ddl_pState" runat="server" Width="30%" 
                                     OnSelectedIndexChanged="ddl_pState_SelectedIndexChanged"
                                    AutoPostBack="true">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_city">
                                    City</label>
                                <%--<asp:TextBox ID="txt_city" Width="60%" runat="server"></asp:TextBox>--%>
                                <asp:DropDownList ID="ddl_City" runat="server" Width="30%">
                                </asp:DropDownList>


                            </td>
                            <td>
                                <%--                                added bt rohit--%>
                                  <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_city">
                                    City</label>
                                <%--<asp:TextBox ID="txt_city" Width="60%" runat="server"></asp:TextBox>--%>
                                <asp:DropDownList ID="ddl_pCity" runat="server" Width="30%">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_pin_code">
                                    Pin Code
                                </label>
                                <asp:TextBox ID="txt_pin_code" Width="30%" runat="server"></asp:TextBox>

                            </td>
                            <td>
                                
<%--                                added by rohit--%>
                                  <label style="display: inline-block; width: 10%; margin-right: 10px;" for="txt_pin_pcode">
                                    Pin Code
                                </label>
                                <asp:TextBox ID="txt_pin_pcode" Width="30%" runat="server"></asp:TextBox>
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
                    <%--     </div>--%>
                     <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                <ContentTemplate>
                    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True"
                        ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                                                    <div>
  <span style="font-size:medium;">   <b> NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</span> <br/> <br/>
                    <div>
                        <asp:Button ID="btnSubmit" Text="Next"   runat="server" OnClick="btnSubmit_Click1" CssClass="button" />
                        <asp:HiddenField ID="hf_age_max" runat="server" />
                        <asp:HiddenField ID="hf_rex" runat="server" />
                        <asp:HiddenField ID="hfExclusivePwd" runat="server" />
                        <asp:HiddenField ID="HFExclusivePwdCategary" runat="server" />
                        <asp:HiddenField ID="hfPhysicalDisable" runat="server" />
                    </div>
                        

                </div>
                                 </ContentTemplate>
                            
                    </asp:UpdatePanel>        
            </div>
        </div>
    </div>
</asp:Content>
