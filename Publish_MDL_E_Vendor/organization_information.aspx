<%@ Page Language="C#" AutoEventWireup="true" CodeFile="organization_information.aspx.cs"
    ValidateRequest="false" Inherits="organization_information" %>

<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Organization Information :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function (e) {

            $("#btn_Save_Continue").click(function (e) {

                var i = 0;
                $("#form1 input[type=text]").each(function () {

                    var p = $(this).val();
                    if (p.match(/([\<])([^\>]{1,})*([\>])/i) != null) {
                        i = i + 1;
                        $(this).val('');
                    }

                });
                if (i > 0) {
                    alert("Html Tags not Allowed");
                    e.preventDefault();
                }

            });
        });

    </script>

    <%------%>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_date_comm_business').blur(function () {
                var sel_date = $('#txt_date_comm_business').val();
                var follow_up_date = $('#hf_Date_of_commencement').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "organization_information.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert(msg.d);
                                $('#txt_date_comm_business').val('');
                            }
                        },
                        failure: function (msg) {

                            alert(msg.d);
                        }
                    });
                }
            });

        });
    </script>
    <%------%>

    <style type="text/css">
        .not-active {
            pointer-events: none;
            cursor: default;
        }
    </style>


    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <!-- according menu -->

            <!-- Session Code -->

    <script type="text/javascript">
        function SessionExpireAlert(timeout) {
            var seconds = timeout / 1000;

            document.getElementsByName("seconds").innerHTML = seconds;
            setInterval(function () {
                seconds--;
                document.getElementById("seconds").innerHTML = seconds;

            }, 1000);
            setTimeout(function () {
                //Show Popup before 20 seconds of timeout.
                $find("mpeTimeout").show();
            }, timeout - 20 * 1000);
            setTimeout(function () {
                window.location = "Index.aspx?s=0";
            }, timeout);
        };
    </script>

    <!--Session Code Ends here -->


</head>
<body>
    <MDL:Header ID="header" runat="server" />
    <div id="menu" runat="server">
        <!--#include file="inc/menu.asp" -->
    </div>
    <div id="dashboard_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_menu.asp" -->
    </div>
    <form id="form1" runat="server">
        <div>
            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div id="main-content">
                <br />
                  <div style="float: right; color: black;">
                            Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
                        </div>
                <br />
                <div id="main-content-inner">
                    <div class="valid_box" runat="server" id="success" visible="false">
                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                    </div>
                    <div class="error_box" runat="server" id="error" visible="false">
                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                    </div>
                    <div class="stepmenu">
                        <ul>
                            <li><a href="organization_information.aspx" class="current"><span class="active">Step
                            <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" />
                            </span>Organization Information</a></li>
                            <li id="legal" runat="server"><a id="href_legal" runat="server" href="legal_information.aspx"><span>Step
                            <asp:Label ID="lbl_legal" runat="server" Text="2" CssClass="deactive" />
                            </span>Legal Information</a></li>
                            <li><a id="href_financial_info" runat="server" href="financial_information.aspx"><span>Step
                            <asp:Label ID="lbl_finance" runat="server" Text="3" CssClass="deactive" />
                            </span>Financial Information</a></li>
                            <li><a id="href_vendor_doc" runat="server" href="Vendor_documents.aspx"><span>Step
                            <asp:Label ID="lbl_original" runat="server" Text="4" CssClass="deactive" />
                            </span>Original Documents</a></li>
                        </ul>
                    </div>
                    <div class="clear">
                    </div>
                    <div class="content-grid">
                        <p class="fs-2 py-3 mt-3"><span class="danger" aria-hidden="true">*</span> denotes mandatory fields</p>
                        <fieldset>
                            <legend><h2> Company / Firm Details</h2></legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr id="tr_Vendor_Name" visible="false" runat="server">
                                    <td width="24%" align="right" valign="middle">Vendor Name
                                    </td>
                                    <td colspan="3" align="left" valign="middle" class="boldmaroon">
                                        <asp:Label ID="lbl_vendor_name" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="tr_vendor_type" visible="false" runat="server">
                                    <td align="right" valign="middle">Vendor Type
                                    </td>
                                    <td colspan="3" align="left" valign="middle" class="boldmaroon">
                                        <asp:Label ID="lbl_vendor_type" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <%--NEW--%>

                            


                                 <tr id="tr_dpsu_vendor" class="dofeildset" visible="true" runat="server">
                                     <td colspan="4">
                                         <fieldset>
                                             <legend>DPSU / Renew Registered Vendor</legend>
                                             <table width="100%">
                                                 <tr>
                                                     <td align="right" valign="middle">
                                                         <!-- Leave empty if legend handles the label -->
                                                     </td>
                                                     <td colspan="3" align="left" valign="middle" class="boldmaroon">
                                                         <asp:RadioButtonList ID="rbtn_DPSU_Vendor" runat="server" RepeatDirection="Horizontal" Enabled="false">
                                                             <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                             <asp:ListItem Value="N">No</asp:ListItem>
                                                         </asp:RadioButtonList>

                                                         <asp:Label ID="lbl_dpsu_vendor" runat="server"></asp:Label>
                                                     </td>
                                                 </tr>
                                             </table>
                                         </fieldset>
                                     </td>
                                 </tr>

                                <tr id="tr_Nature_of_Business" visible="false" runat="server">
                                    <td align="right" valign="middle">Nature of Business
                                    </td>
                                    <td colspan="3" align="left" valign="middle" class="boldmaroon">
                                        <asp:Label ID="lbl_nature_business" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="tr_Typ_of_Industry" visible="false" runat="server">
                                    <td align="right" valign="middle"><label for="ddl_Industry_type">Type of Company</label>
                                    </td>
                                    <td colspan="3" align="left" valign="middle" class="boldmaroon">
                                        <asp:DropDownList ID="ddl_Industry_type" runat="server" aria-describedby="rfv_ddl_Industry_type" CssClass="width326" TabIndex="4" Enabled="false">
                                        </asp:DropDownList>
                                        <%--  <asp:Label ID="lbl_type_Industry" runat="server"></asp:Label>--%>
                                        <asp:RequiredFieldValidator ID="rfv_ddl_Industry_type" runat="server" ErrorMessage="Select Type of Company"
                                            InitialValue="0" ControlToValidate="ddl_Industry_type">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_Directors" runat="server" visible="false">
                                    <td align="right" valign="top"><label for="txt_name_of_director">Names of Directors</label><span class="star">*</span>
                                    </td>
                                    <td colspan="3" align="left" valign="middle">
                                        <asp:TextBox ID="txt_name_of_director" aria-describedby="Required_txt_name_of_director" runat="server" class="width320" cols="150"
                                            onKeyUp="TextBoxMaxLength1(this, '', 200)" Rows="3" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Required_txt_name_of_director" runat="server" ControlToValidate="txt_name_of_director"
                                            ErrorMessage="Names of Directors">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="Filteredtxt_name_of_director" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                            InvalidChars="<>" TargetControlID="txt_name_of_director" FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr id="tr_Date_commencement_business" runat="server" visible="false" class="width130">
                                    <td align="right" valign="middle">
                                        
                                        <label for="txt_date_comm_business">Date of commencement of<br />
                                        business</label><span class="star">*</span>
                                    </td>
                                    <td colspan="3" align="left" valign="top">
                                   <%--    <asp:TextBox ID="txt_date_comm_business"  aria-describedby="Required_txt_date_comm_business" runat="server" class="width170"></asp:TextBox>
                                        <cc1:CalendarExtender ID="cal_business" runat="server" TargetControlID="txt_date_comm_business"
                                            Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="Required_txt_date_comm_business" runat="server" ControlToValidate="txt_date_comm_business"
                                            ErrorMessage="Date of commencement of business">*</asp:RequiredFieldValidator>--%>

                                        <asp:TextBox
                                            ID="txt_date_comm_business"
                                            runat="server"
                                            CssClass="width170"
                                            placeholder="DD/MM/YYYY">
                                        </asp:TextBox>

                                        <asp:RequiredFieldValidator
                                            ID="rfvDate"
                                            runat="server"
                                            ControlToValidate="txt_date_comm_business"
                                            ValidationGroup="submit"
                                            ErrorMessage="Please enter date"
                                            Display="Dynamic" />

                                        <asp:RegularExpressionValidator
                                            ID="revDate"
                                            runat="server"
                                            ControlToValidate="txt_date_comm_business"
                                            ValidationGroup="submit"
                                            ErrorMessage="Date format should be DD/MM/YYYY"
                                            ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[0-2])[-/.](19|20)\d\d$"
                                            Display="Dynamic" />
                                    </td>
                                </tr>
                                <tr id="tr_Proprietors" runat="server" visible="false">
                                    <td align="right" valign="top"><label for="txt_name_Proprietors">Names of Proprietors</label><span class="star">*</span>
                                    </td>
                                    <td width="50%" align="left" valign="middle">
                                        <asp:TextBox ID="txt_name_Proprietors" aria-describedby="Requiredtxt_name_Proprietors" runat="server" class="width320" cols="150"
                                            onKeyUp="TextBoxMaxLength1(this, '', 200)" Rows="3" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxt_name_Proprietors" runat="server" ControlToValidate="txt_name_Proprietors"
                                            ErrorMessage="Names of Proprietors">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="Filteredtxt_name_Proprietors" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                            InvalidChars="<>" TargetControlID="txt_name_Proprietors" FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td width="13%" align="left" valign="top">&nbsp;
                                    </td>
                                    <td width="13%" align="left" valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_Partners" runat="server" visible="false">
                                    <td align="right" valign="top"><label for="txt_name_Partners">Names of Partners</label><span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:TextBox ID="txt_name_Partners" aria-describedby="Requiredtxt_name_Partners" runat="server" class="width320" cols="150" onKeyUp="TextBoxMaxLength1(this, '', 200)"
                                            Rows="3" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxt_name_Partners" runat="server" ControlToValidate="txt_name_Partners"
                                            ErrorMessage="Names of Partners">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="Filteredtxt_name_Partners" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                            InvalidChars="<>" TargetControlID="txt_name_Partners" FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td align="left" valign="top">&nbsp;
                                    </td>
                                    <td align="left" valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_company_firm" runat="server" visible="false">
                                    <td align="right" valign="top"><label for="ddl_company_firm">Company / Firm Registered<br />
                                        with major</label>
                                    </td>
                                    <td align="left" valign="top">
                                        <asp:DropDownList ID="ddl_company_firm" class="width320" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top">&nbsp;
                                    </td>
                                    <td align="left" valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_Indian_Representative" runat="server" visible="false">
                                    <td align="right" valign="top"><label for="txt_Indian_Representative">Name of Your Indian Representative</label>
                                    </td>
                                    <td align="left" valign="top">
                                        <asp:TextBox ID="txt_Indian_Representative" runat="server" class="width320" MaxLength="140"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="Filteredtxt_Indian_Representative" runat="server"
                                            FilterType="Custom,UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_Indian_Representative"
                                            FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td align="left" valign="top">&nbsp;
                                    </td>
                                    <td align="left" valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_item_manufacture" runat="server" visible="false">
                                    <td align="right" valign="middle"><label for="txt_item_manufacture">Product of supply for<br />
                                        which registration Sought </label><span class="star">*</span>
                                    </td>
                                    <td colspan="3" align="left" valign="middle">
                                        <asp:TextBox ID="txt_item_manufacture" runat="server" MaxLength="150" class="width320"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Required_txt_item_manufacture" runat="server" ErrorMessage="Enter Product of supply for which registration Sought"
                                            ControlToValidate="txt_item_manufacture">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="Filteredtxt_item_manufacture" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                            InvalidChars="<>" TargetControlID="txt_item_manufacture" FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr id="tr_service_reg_sought" runat="server" visible="false">
                                    <td align="right" valign="middle"><label for="txt_service_reg_sought">Service for which<br />
                                        registration sought</label> <span class="star">*</span>
                                    </td>
                                    <td colspan="3" align="left" valign="middle">
                                        <asp:TextBox ID="txt_service_reg_sought" aria-describedby="Required_tr_sought" runat="server" MaxLength="150" class="width320"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Required_tr_sought" runat="server" ErrorMessage="Enter Service for which registration sought"
                                            ControlToValidate="txt_service_reg_sought">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="Filteredtxt_service_reg_sought" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                            InvalidChars="<>" TargetControlID="txt_service_reg_sought" FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <%--new--%>
                                <tr id="tr_MSME_sts" runat="server">
                                    <td colspan="4">
                                        <fieldset>
                                            <legend>MSME Registered</legend>
                                            <table width="100%">
                                                <tr>
                                                    <td align="right" valign="middle">
                                                        <!-- Label already covered in legend -->
                                                    </td>
                                                    <td colspan="3" align="left" valign="middle">
                                                        <asp:RadioButtonList ID="rbtn_msme_sts" aria-describedby="RequiredFieldValidator2" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbtn_msme_sts_SelectedIndexChanged">
                                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                            <asp:ListItem Value="N">No</asp:ListItem>
                                                        </asp:RadioButtonList>

                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                                            ControlToValidate="rbtn_msme_sts"
                                                            ErrorMessage="Select MSME Registered">*</asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>

                               <tr id="tr_category" runat="server" visible="false">
    <td colspan="4">
        <fieldset>
            <legend>MSME Category</legend>
            <table width="100%">
                <tr>
                    <td align="right" valign="middle">
                        <!-- Label handled by legend -->
                         <label for="rbtn_MSME_category" class="sr-only">MSME category</label>
                    </td>
                    <td colspan="3" align="left" valign="middle">
                        <asp:RadioButtonList ID="rbtn_MSME_category" aria-describedby="rfv_rbtn_DPSU_Vendor" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Value="1">Micro</asp:ListItem>
                            <asp:ListItem Value="2">Small</asp:ListItem>
                            <asp:ListItem Value="3">Medium</asp:ListItem>
                        </asp:RadioButtonList>

                        <asp:RequiredFieldValidator ID="rfv_rbtn_DPSU_Vendor" runat="server"
                            ControlToValidate="rbtn_MSME_category"
                            ErrorMessage="Select MSME category">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
            </table>
        </fieldset>
    </td>
</tr>

                               <tr id="tr_scst_Sts" runat="server">
    <td colspan="4">
        <fieldset>
            <legend>Owner belongs to SC/ST</legend>
            <table width="100%">
                <tr>
                    <td align="right" valign="middle">
                        <!-- Label replaced by legend -->
                    </td>
                    <td colspan="3" align="left" valign="middle">
                        <asp:RadioButtonList ID="rbtn_OwnerSCST" aria-describedby="RequiredFieldValidator3" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                            <asp:ListItem Value="N">No</asp:ListItem>
                        </asp:RadioButtonList>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                            ControlToValidate="rbtn_OwnerSCST"
                            ErrorMessage="Select SC/ST Owner Status">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
            </table>
        </fieldset>
    </td>
</tr>

                            </table>
                        </fieldset>

                        <fieldset id="fieldset_reg_office" runat="server" visible="true">
                            <legend> <h2> Registered Office Details</h2></legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td colspan="2" align="left" valign="top">
                                        <div class="notes">
                                            Kindly fill the details of Head Office
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="60%" valign="top" id="td_reg_office_address" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="top"><label for="txt_office_address">Address</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="top">
                                                    <asp:TextBox ID="txt_office_address" aria-describedby="Requiredtxt_office_address" runat="server" TextMode="MultiLine" Width="300"
                                                        cols="50" Rows="2" class="width320" onKeyUp="TextBoxMaxLength1(this, '', 200)"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_office_address" runat="server" ControlToValidate="txt_office_address"
                                                        ErrorMessage="Registered Office Address">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_office_address" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="<>" TargetControlID="txt_office_address" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="40%" align="left" valign="top" id="td_reg_office_Country" runat="server"
                                        visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="ddl_office_Country">Country</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:DropDownList ID="ddl_office_Country" aria-describedby="Requiredddl_office_Country" class="width200" runat="server" AutoPostBack="True"
                                                        OnSelectedIndexChanged="ddl_office_Country_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="Requiredddl_office_Country" runat="server" ErrorMessage="Select Registered Office Country"
                                                        InitialValue="0" ControlToValidate="ddl_office_Country">*</asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_reg_office_State" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="ddl_office_state">State</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                        <tr>
                                                            <td width="10%">
                                                                <asp:UpdatePanel ID="updatepanel3" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="ddl_office_state" aria-describedby="Requiredddl_office_state" class="width200" runat="server" AutoPostBack="True"
                                                                            OnSelectedIndexChanged="ddl_office_state_SelectedIndexChanged">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                        <asp:AsyncPostBackTrigger ControlID="ddl_office_Country" EventName="SelectedIndexChanged" />
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td width="90%">
                                                                <asp:RequiredFieldValidator ID="Requiredddl_office_state" runat="server" ErrorMessage="Select Registered Office State"
                                                                    InitialValue="0" ControlToValidate="ddl_office_state">*</asp:RequiredFieldValidator>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_reg_office_City" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="ddl_office_city">City</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel2" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_office_city" class="width200" aria-describedby="Requiredddl_office_city" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_office_city_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="Requiredddl_office_city" runat="server" ErrorMessage="Select Registered Office City"
                                                                InitialValue="0" ControlToValidate="ddl_office_city">*</asp:RequiredFieldValidator>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_office_state" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td></td>
                                                <td>
                                                    <asp:UpdatePanel ID="updatepanel8" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txt_office_OtherCity" aria-describedby="rfv_txt_office_OtherCity" runat="server" class="width200" placeholder="Other City Name" Visible="false"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfv_txt_office_OtherCity" runat="server" ControlToValidate="txt_office_OtherCity"
                                                                ErrorMessage="Registered Office City Name">*</asp:RequiredFieldValidator>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_office_city" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>

                                <tr id="tr_reg_office_Pincode" runat="server" visible="true">
                                    <td valign="top">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="txt_office_pincode">Pin Code</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_office_pincode" aria-describedby="Requiredtxt_office_pincode" runat="server" class="width200" MaxLength="6"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_office_pincode" runat="server" ControlToValidate="txt_office_pincode"
                                                        ErrorMessage="Registered Office Pin Code">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_office_pincode" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="<>" TargetControlID="txt_office_pincode" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="tr_reg_office_Contact_person" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="txt_office_contactperson">Contact Person</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_office_contactperson" aria-describedby="Requiredtxt_office_contactperson" runat="server" class="width200" MaxLength="80"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_office_contactperson" runat="server"
                                                        ControlToValidate="txt_office_contactperson" ErrorMessage="Registered Office Contact Person">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_office_contactperson" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="tr_reg_office_designation" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="txt_office_designation">Designation</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_office_designation" aria-describedby="Requiredtxt_office_designation" runat="server" class="width200" MaxLength="45"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_office_designation" runat="server" ControlToValidate="txt_office_designation"
                                                        ErrorMessage="Registered Office Designation">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_office_designation" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="tr_reg_office_email" runat="server" visible="true">
                                    <td valign="top">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="txt_office_email">E-mail ID</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_office_email" runat="server" Width="300" aria-describedby="RequiredFieldValidator1 RegularExpressionValidator1" class="width320" MaxLength="80"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_office_email"
                                                        ErrorMessage="Enter Registered Office Email Id">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_office_email"
                                                        ErrorMessage="Please enter valid Registered Office E-mail ID e.g. abc@xyz.com"
                                                        ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_reg_office_faxno" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="Requiredtxt_Office_Faxno">Fax No </label>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Office_Faxno" runat="server" aria-describedby="Requiredtxt_Office_Faxno" class="width200" MaxLength="15"></asp:TextBox>
                                                    <%--    <asp:RequiredFieldValidator ID="Requiredtxt_Office_Faxno" runat="server" ControlToValidate="txt_Office_Faxno"
                                                        ErrorMessage="Registered Office Fax No">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Office_Faxno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_reg_office_Phoneno" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="txt_office_phoneno">Phone No </label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_office_phoneno" runat="server" aria-describedby="Requiredtxt_office_phoneno" class="width200" MaxLength="15"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_office_phoneno" runat="server" ControlToValidate="txt_office_phoneno"
                                                        ErrorMessage="Registered Office Phone No">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_office_phoneno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_reg_office_Mobile_no" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="txt_office_Mobile_no">Mobile No.</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_office_Mobile_no" aria-describedby="rfv_txt_office_Mobile_no" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_office_Mobile_no" />

                                                    <asp:RequiredFieldValidator ID="rfv_txt_office_Mobile_no" runat="server" ControlToValidate="txt_office_Mobile_no"
                                                        ErrorMessage="Registered Office Mobile No">*</asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>

                        <fieldset id="fieldset_Factory_Details" runat="server" visible="false">
                            <legend>Factory Details</legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td colspan="2" align="left" valign="top">
                                        <div class="notes">
                                            Kindly fill the details of Main Factory
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="60%" valign="top" id="td_Factory_address" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">

                                            <tr>
                                                <td width="40%" align="right" valign="top">
                                                    <asp:CheckBox ID="chk_RegisteredOffice" runat="server" OnCheckedChanged="chk_RegisteredOffice_CheckedChanged" AutoPostBack="true" /></td>
                                                <td width="60%" align="left" valign="top">Same as Above</td>
                                            </tr>
                                            <tr>
                                                <td width="40%" align="right" valign="top"><label for="txt_Factory_address">Address</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="top">
                                                    <asp:TextBox ID="txt_Factory_address" aria-describedby="Required_txt_Factory_address" runat="server" cols="50" Rows="2" Width="300"
                                                        class="width320" TextMode="MultiLine" onKeyUp="TextBoxMaxLength1(this, '', 200)"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Required_txt_Factory_address" runat="server" ControlToValidate="txt_Factory_address"
                                                        ErrorMessage="Factory Address">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Factory_address" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="<>" TargetControlID="txt_Factory_address" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="40%" align="left" valign="top" id="td_Factory_country" runat="server"
                                        visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="ddl_Factory_country">Country</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:DropDownList ID="ddl_Factory_country" aria-describedby="Requiredddl_Factory_country" class="width200" runat="server" AutoPostBack="True"
                                                        OnSelectedIndexChanged="ddl_Factory_country_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="Requiredddl_Factory_country" runat="server" ErrorMessage="Select Factory Country"
                                                        InitialValue="0" ControlToValidate="ddl_Factory_country">*</asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_factory_State" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="ddl_Factory_state">State</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                        <tr>
                                                            <td width="12%">
                                                                <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="ddl_Factory_state" aria-describedby="Requiredddl_Factory_state" class="width200" runat="server" AutoPostBack="True"
                                                                            OnSelectedIndexChanged="ddl_Factory_state_SelectedIndexChanged">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                        <asp:AsyncPostBackTrigger ControlID="ddl_Factory_country" EventName="SelectedIndexChanged" />
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td width="91%">
                                                                <asp:RequiredFieldValidator ID="Requiredddl_Factory_state" runat="server" InitialValue="0"
                                                                    ControlToValidate="ddl_Factory_state" ErrorMessage="Select Factory State">*</asp:RequiredFieldValidator>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_factory_City" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="ddl_Factory_city">City</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel10" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_Factory_city" class="width200" aria-describedby="Required_ddl_Factory_city" runat="server" Width="190" AutoPostBack="true" OnSelectedIndexChanged="ddl_Factory_city_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="Required_ddl_Factory_city" runat="server" ErrorMessage="Select Factory City"
                                                                InitialValue="0" ControlToValidate="ddl_Factory_city">*</asp:RequiredFieldValidator>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_Factory_state" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td></td>
                                                <td>
                                                    <asp:UpdatePanel ID="updatepanel11" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txt_Factory_OtherCity" runat="server" class="width200" placeholder="Other City Name" Visible="false"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfv_txt_Factory_OtherCity" runat="server" ControlToValidate="txt_Factory_OtherCity"
                                                                ErrorMessage="Factory City Name">*</asp:RequiredFieldValidator>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_Factory_city" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="tr_Factory_pincode" runat="server" visible="true">
                                    <td valign="top">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="txt_Factory_pincode">Pin Code</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Factory_pincode" runat="server" class="width200" MaxLength="6"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_Factory_pincode" runat="server" ControlToValidate="txt_Factory_pincode"
                                                        ErrorMessage="Factory Pincode">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Factory_pincode" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="<>" TargetControlID="txt_Factory_pincode" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_Factory_Contact_Person" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"> <label for="txt_Factory_contact_person">Contact Person</label> <span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Factory_contact_person" runat="server" class="width200" MaxLength="80"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_Factory_contact_person" runat="server"
                                                        ControlToValidate="txt_Factory_contact_person" ErrorMessage="Factory Contact Person">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_Factory_contact_person" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_Factory_Designation" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="txt_Factory_designation">Designation</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Factory_designation" runat="server" class="width200" MaxLength="45"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_Factory_designation" runat="server" ControlToValidate="txt_Factory_designation"
                                                        ErrorMessage="Factory Designation">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_Factory_designation" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="tr_Factory_E_mail_ID" runat="server" visible="true">
                                    <td valign="top">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="txt_Factory_email">E-mail ID</label><span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Factory_email" runat="server" Width="300" class="width320" MaxLength="80"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Req_txt_emailid" runat="server" ControlToValidate="txt_Factory_email"
                                                        ErrorMessage="Enter Factory Email Id">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Factory_email" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="+,!,#,$,%,^,*,(,),-,|,~,&,_,?,/,<,>,?,\,/,:,;,[=],[`],[,],{,}"
                                                        TargetControlID="txt_Factory_email" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                    <asp:RegularExpressionValidator ID="Regular_txt_emailid" runat="server" ControlToValidate="txt_Factory_email"
                                                        ErrorMessage="Please enter valid Factory E-mail ID e.g. abc@xyz.com" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_Factory_Fax_No" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="txt_Factory_Faxno">Fax No </label>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Factory_Faxno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <%--<asp:RequiredFieldValidator ID="Requiredtxt_Factory_Faxno" runat="server" ControlToValidate="txt_Factory_Faxno"
                                                        ErrorMessage="Factory Fax No">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Factory_Faxno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_Factory_phoneno" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="txt_Factory_phoneno">Phone No</label> <span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Factory_phoneno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="Requiredtxt_Factory_phoneno" runat="server" ControlToValidate="txt_Factory_phoneno"
                                                        ErrorMessage="Factory Phone No">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Factory_phoneno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_Factory_mobile_no" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="txt_Factory_mobile_no">Mobile No.</label> <span class="star">*</span>
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Factory_mobile_no" runat="server" class="width200" MaxLength="15"></asp:TextBox>

                                                    <asp:RequiredFieldValidator ID="rfv_txt_Factory_mobile_no" runat="server" ControlToValidate="txt_Factory_mobile_no"
                                                        ErrorMessage="Factory Mobile No">*</asp:RequiredFieldValidator>

                                                    <%--   <asp:RegularExpressionValidator ID="rev_txt_Factory_mobile_no" runat="server" ControlToValidate="txt_Factory_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                                        ValidationExpression="[0-9]{10}">*</asp:RegularExpressionValidator>--%>

                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Factory_mobile_no" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>

                        <fieldset id="fieldset_Sales_Office" runat="server" visible="false">
                            <legend> <h2> Sales Office / Correspondence Sales Office / Correspondence Details</h2> </legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td colspan="2" align="left" valign="top">
                                        <div class="notes">
                                        Kindly fill the details of Sales Office
                                    </td>
                                </tr>
                                <tr>
                                    <td width="60%" valign="top" id="td_sales_office_address" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="top"><label for="txt_sale_office_address">Address</label> 
                                                </td>
                                                <td width="60%" align="left" valign="top">
                                                    <asp:TextBox ID="txt_sale_office_address" runat="server" Width="300" TextMode="MultiLine"
                                                        cols="50" Rows="2" class="width320" onKeyUp="TextBoxMaxLength1(this, '', 200)"></asp:TextBox>
                                                    <%--   <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_Office_Faxno"
                                                        ErrorMessage="Sales Office Fax No">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_sale_office_address" runat="server"
                                                        FilterType="Custom,UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_sale_office_address"
                                                        FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="40%" align="left" valign="top" id="td_sales_office_country" runat="server"
                                        visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle"><label for="ddl_sale_office_country">Country</label> 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:DropDownList ID="ddl_sale_office_country" class="width200" runat="server" AutoPostBack="True"
                                                        OnSelectedIndexChanged="ddl_sale_office_country_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <%--  <asp:RequiredFieldValidator ID="Requiredddl_sale_office_country" runat="server" ErrorMessage="Select Sale Office Country"
                                                        InitialValue="0" ControlToValidate="ddl_sale_office_country">*</asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_sales_office_state" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle"><label for="ddl_sales_office_state">State</label> 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel5" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_sales_office_state" class="width200" runat="server" OnSelectedIndexChanged="ddl_sales_office_state_SelectedIndexChanged"
                                                                AutoPostBack="True">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_sale_office_country" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                    <%--   <asp:RequiredFieldValidator ID="Requiredddl_sales_office_state" runat="server" ErrorMessage="Select Sales Office State"
                                                        InitialValue="0" ControlToValidate="ddl_sales_office_state">*</asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_sales_office_City" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">City 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel4" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_Sales_Office_city" class="width200" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Sales_Office_city_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                            <%--  <asp:RequiredFieldValidator ID="Requiredddl_Sales_Office_city" runat="server" ErrorMessage="Select Sales Office City"
                                                                InitialValue="0" ControlToValidate="ddl_Sales_Office_city">*</asp:RequiredFieldValidator>--%>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_sales_office_state" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td>
                                                    <asp:UpdatePanel ID="updatepanel12" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txt_Sales_Office_OtherCity" runat="server" class="width200" placeholder="Other City Name" Visible="false"></asp:TextBox>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_Sales_Office_city" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_sales_office_Pin_Code" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle">Pin Code 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_sale_office_pincode" runat="server" class="width200" MaxLength="6"></asp:TextBox>
                                                    <%-- <asp:RequiredFieldValidator ID="Requiredtxt_sale_office_pincode" runat="server" ControlToValidate="txt_sale_office_pincode"
                                                        ErrorMessage="Sales Office Pin Code">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_sale_office_pincode" runat="server"
                                                        FilterType="Custom,UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_sale_office_pincode"
                                                        FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_sales_office_contact_person" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle">Contact Person 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_sale_office_Contactperson" runat="server" class="width200" MaxLength="80"></asp:TextBox>
                                                    <%--    <asp:RequiredFieldValidator ID="Requiredtxt_sale_office_Contactperson" runat="server"
                                                        ControlToValidate="txt_sale_office_Contactperson" ErrorMessage="Sales Office Contact Person">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_sale_office_Contactperson" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_sales_office_Designation" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Designation 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_sale_office_designation" runat="server" class="width200" MaxLength="45"></asp:TextBox>
                                                    <%-- <asp:RequiredFieldValidator ID="Requiredtxt_sale_office_designation" runat="server"
                                                        ControlToValidate="txt_sale_office_designation" ErrorMessage="Sales Office Designation">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender23" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_sale_office_designation" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_sales_office_email_id" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle">E-mail ID 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_sale_office_email" runat="server" Width="300" class="width320"
                                                        MaxLength="80"></asp:TextBox>
                                                    <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_sale_office_email"
                                                        ErrorMessage="Enter Sales Office Email Id">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_sale_office_email" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="+,!,#,$,%,^,*,(,),-,|,~,&,_,?,/,<,>,?,\,/,:,;,[=],[`],[,],{,}"
                                                        TargetControlID="txt_sale_office_email" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_sale_office_email"
                                                        ErrorMessage="Please enter valid Sales Office E-mail ID e.g. abc@xyz.com" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                    <td valign="top" id="td_sales_office_Faxno" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Fax No 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_sale_office_faxno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <%-- <asp:RequiredFieldValidator ID="Requiredtxt_sale_office_faxno" runat="server" ControlToValidate="txt_sale_office_faxno"
                                                        ErrorMessage="Sales Office Office Fax No">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_sale_office_faxno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>


                                </tr>
                                <tr>
                                    <td valign="top" id="td_sales_office_phoneno" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="40%" align="right" valign="middle">Phone No 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_sale_office_phoneno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <%--    <asp:RequiredFieldValidator ID="Requiredtxt_sale_office_phoneno" runat="server" ControlToValidate="txt_sale_office_phoneno"
                                                        ErrorMessage="Sales Office Phone No">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_sale_office_phoneno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_sales_office_Mobile_no" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Mobile No.
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_sale_office_Mobile_no" runat="server" class="width200" MaxLength="15"></asp:TextBox>

                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_sale_office_Mobile_no" />

                                                    <%-- <asp:RegularExpressionValidator ID="rev_txt_sale_office_Mobile_no" runat="server" ControlToValidate="txt_sale_office_Mobile_no" ErrorMessage="Enter valid Mobile Number"
                                                        ValidationExpression="[0-9]{10}">*</asp:RegularExpressionValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                </tr>
                            </table>
                        </fieldset>
                        <fieldset id="fieldset_Godown_warehouse" runat="server" visible="true">
                            <legend>Godown / Warehouse Details</legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td colspan="2" align="left" valign="top">
                                        <div class="notes">
                                            Kindly fill the details of Major Go Down / Warehouse
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="60%" valign="top" id="td_godown_address" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="top">Address 
                                                </td>
                                                <td width="60%" align="left" valign="top">
                                                    <asp:TextBox ID="txt_Warehouse_address" runat="server" cols="50" Rows="2" TextMode="MultiLine"
                                                        class="width320" onKeyUp="TextBoxMaxLength1(this, '', 200)"></asp:TextBox>
                                                    <%--   <asp:RequiredFieldValidator ID="Requiredtxt_Warehouse_address" runat="server" ControlToValidate="txt_Warehouse_address"
                                                        ErrorMessage="Go Down/ Warehouse Address">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Warehouse_address" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="<>" TargetControlID="txt_Warehouse_address" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="38%" align="left" valign="top" id="td_godown_Country" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Country 
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:DropDownList ID="ddl_Warehouse_Country" class="width200" runat="server" AutoPostBack="True"
                                                        OnSelectedIndexChanged="ddl_Warehouse_Country_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <%--     <asp:RequiredFieldValidator ID="Requireddl_Warehouse_Country" runat="server" ErrorMessage="Select Go Down/ Warehouse Country"
                                                        InitialValue="0" ControlToValidate="ddl_Warehouse_Country">*</asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_godown_State" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">State 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel7" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_warehouse_state" class="width200" runat="server" AutoPostBack="True"
                                                                OnSelectedIndexChanged="ddl_warehouse_state_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_Warehouse_Country" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                    <%--    <asp:RequiredFieldValidator ID="Requiredddl_warehouse_state" runat="server" ErrorMessage="Select Go Down/ Warehouse State"
                                                        InitialValue="0" ControlToValidate="ddl_warehouse_state">*</asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_godown_City" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">City 
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel6" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_warehouse_city" class="width200" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_warehouse_city_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                            <%--  <asp:RequiredFieldValidator ID="Requiredddl_warehouse_city" runat="server" ErrorMessage="Select Go Down/ Warehouse City"
                                                                InitialValue="0" ControlToValidate="ddl_warehouse_city">*</asp:RequiredFieldValidator>--%>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_warehouse_state" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td>
                                                    <asp:UpdatePanel ID="updatepanel13" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txt_warehouse_OtherCity" runat="server" class="width200" placeholder="Other City Name" Visible="false"></asp:TextBox>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_warehouse_city" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_godown_Pincode" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Pin Code
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Warehouse_pincode" runat="server" class="width200" MaxLength="6"></asp:TextBox>
                                                    <%--<asp:RequiredFieldValidator ID="Requiredtxt_Warehouse_pincode" runat="server" ControlToValidate="txt_Warehouse_pincode"
                                                        ErrorMessage="Go Down/ Warehouse Pin Code">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Warehouse_pincode" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="<>" TargetControlID="txt_Warehouse_pincode" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_godown_Contact_person" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Contact Person 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Warehouse_contatperoson" runat="server" class="width200" MaxLength="80"></asp:TextBox>
                                                    <%--     <asp:RequiredFieldValidator ID="Requiredtxt_Warehouse_contatperoson" runat="server"
                                                        ControlToValidate="txt_Warehouse_contatperoson" ErrorMessage="Go Down/ Warehouse Contact Person">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_Warehouse_contatperoson" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_godown_Contact_Designation" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Designation 
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Warehouse_designation" runat="server" class="width200" MaxLength="45"></asp:TextBox>
                                                    <%--     <asp:RequiredFieldValidator ID="Requiredtxt_Warehouse_designation" runat="server"
                                                        ControlToValidate="txt_Warehouse_designation" ErrorMessage="Go Down/ Warehouse Designation">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender24" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_Warehouse_designation" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_godown_Contact_E_mail_ID" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">E-mail ID 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Warehouse_email" runat="server" class="width300" MaxLength="80"></asp:TextBox>
                                                    <%--    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_Warehouse_email"
                                                        ErrorMessage="Enter Go Down/ Warehouse Email Id">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Warehouse_email" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                        InvalidChars="+,!,#,$,%,^,*,(,),-,|,~,&,_,?,/,<,>,?,\,/,:,;,[=],[`],[,],{,}"
                                                        TargetControlID="txt_Warehouse_email" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txt_Warehouse_email"
                                                        ErrorMessage="Please enter valid Go Down/ Warehouse E-mail ID e.g. abc@xyz.com"
                                                        ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                    <td valign="top" id="td_godown_Contact_Fax_No" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Fax No 
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Warehouse_faxno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <%-- <asp:RequiredFieldValidator ID="Requiredtxt_Warehouse_faxno" runat="server" ControlToValidate="txt_Warehouse_faxno"
                                                        ErrorMessage="Go Down/ Warehouse Fax No">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Warehouse_faxno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>


                                </tr>
                                <tr>
                                    <td valign="top" id="td_godown_Contact_Phone_No" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Phone No 
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Warehouse_phoneno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <%-- <asp:RequiredFieldValidator ID="Requiredtxt_Warehouse_phoneno" runat="server" ControlToValidate="txt_Warehouse_phoneno"
                                                        ErrorMessage="Go Down/ Warehouse Phone No">*</asp:RequiredFieldValidator>--%>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Warehouse_phoneno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_godown_Contact_Mobile_No" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Mobile No.
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Warehouse_Mobile_no" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Warehouse_Mobile_no" />
                                                    <%--    <asp:RegularExpressionValidator ID="rev_txt_Warehouse_Mobile_no" runat="server" ControlToValidate="txt_Warehouse_Mobile_no" ErrorMessage="Enter valid Mobile Number"
                                                        ValidationExpression="[0-9]{10}">*</asp:RegularExpressionValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <fieldset id="fieldset_Sales_Services" runat="server" visible="false">
                            <legend>Authorized After Sales Services Stations / Agencies in India </legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="2">
                                <tr>
                                    <td colspan="2" align="left" valign="top">
                                        <div class="notes">
                                            If applicable
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="60%" valign="top" id="td_Sales_Services_address" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="top">Address
                                                </td>
                                                <td width="60%" align="left" valign="top">
                                                    <asp:TextBox ID="txt_Sales_Services_name" class="width320" MaxLength="100" runat="server"
                                                        TextMode="MultiLine" onKeyUp="TextBoxMaxLength1(this, '', 200)"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Sales_Services_name" runat="server"
                                                        FilterType="Custom,UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_Sales_Services_name"
                                                        FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="38%" align="left" valign="top" id="td_Sales_Services_Country" runat="server"
                                        visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Country
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:DropDownList ID="ddl_Sales_Services_country" class="width200" runat="server"
                                                        AutoPostBack="True" OnSelectedIndexChanged="ddl_Sales_Services_country_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_Sales_Services_State" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">State
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel9" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_Sales_Services_state" class="width200" runat="server" AutoPostBack="True"
                                                                OnSelectedIndexChanged="ddl_Sales_Services_state_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_Sales_Services_country" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_Sales_Services_City" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">City :
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepane_sales" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddl_Sales_Services_city" class="width200" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Sales_Services_city_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_Sales_Services_state" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td>
                                                    <asp:UpdatePanel ID="updatepanel14" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txt_Sales_Services_OtherCity" runat="server" class="width200" placeholder="Other City Name" Visible="false"></asp:TextBox>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_Sales_Services_city" EventName="SelectedIndexChanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_Sales_Services_Pincode" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Pin Code
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Sales_Services_pincode" runat="server" class="width200" MaxLength="6"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Sales_Services_pincode" runat="server"
                                                        FilterType="Custom,UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_Sales_Services_pincode"
                                                        FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_Sales_Services_Contact_person" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Contact Person
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Sales_Services_contactperson" runat="server" class="width200"
                                                        MaxLength="80"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_Sales_Services_contactperson" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_Sales_Services_Designation" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Designation
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Sales_Services_designation" runat="server" class="width200"
                                                        MaxLength="45"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender25" runat="server" FilterType="UppercaseLetters,LowercaseLetters, Custom"
                                                        ValidChars=". " TargetControlID="txt_Sales_Services_designation" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" id="td_Sales_Services_Email_id" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">E-mail ID
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Sales_Services_email" runat="server" class="width300" MaxLength="80"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Sales_Services_email" runat="server"
                                                        FilterType="Custom,UppercaseLetters,LowercaseLetters" InvalidChars="+,!,#,$,%,^,*,(,),-,|,~,&,_,?,/,<,>,?,\,/,:,;,[=],[`],[,],{,}"
                                                        TargetControlID="txt_Sales_Services_email" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_Sales_Services_email"
                                                        ErrorMessage="Please enter valid Sales Services E-mail ID e.g. abc@xyz.com" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_Sales_Services_faxno" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Fax No
                                                </td>
                                                <td width="62%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Sales_Services_faxno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Sales_Services_faxno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                </tr>
                                <tr>
                                    <td valign="top" id="td_Sales_Services_Phoneno" runat="server" visible="false">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Phone No
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Sales_Services_phoneno" runat="server" class="width200" MaxLength="15"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Sales_Services_phoneno" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top" id="td_Sales_Services_Mobile_no" runat="server" visible="true">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            <tr>
                                                <td width="38%" align="right" valign="middle">Mobile No.
                                                </td>
                                                <td width="60%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_Sales_Services_Mobile_no" runat="server" class="width200" MaxLength="15"></asp:TextBox>

                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                        TargetControlID="txt_Sales_Services_Mobile_no" />
                                                    <%--   <asp:RegularExpressionValidator ID="rev_txt_Sales_Services_Mobile_no" runat="server" ControlToValidate="txt_Sales_Services_Mobile_no" ErrorMessage="Enter valid Mobile Number"
                                                        ValidationExpression="[0-9]{10}">*</asp:RegularExpressionValidator>--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                    <asp:Button ID="btn_Save_Continue" runat="server" class="button" Text="Save and Continue"
                                        OnClick="btn_Save_Continue_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                        HeaderText="Below fields are mandatory to process your application" ShowSummary="False" />
                                </td>
                            </tr>
                        </table>
                        <asp:HiddenField ID="hflogin_vendor_type" runat="server" />
                        <asp:HiddenField ID="hf_Date_of_commencement" runat="server" />
                        <asp:HiddenField ID="hf_msme_sts" runat="server" />
                        <asp:HiddenField ID="hf_MSME_category" runat="server" />
                        <asp:HiddenField ID="hf_OwnerSCST" runat="server" />
                        <asp:HiddenField ID="hf_trader" runat="server" />

                    </div>
                </div>
            </div>
        </div>
    </form>
    <!--#include file="inc/footer.asp" -->
</body>
</html>
