<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeFile="legal_information_ren.aspx.cs" Inherits="Publish_MDL_E_Vendor_legal_information_ren" %>


<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Legal Information :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <!-- according menu -->
</head>
<body>
    <MDL:Header ID="header" runat="server" />
    <div id="menu" runat="server">
           <!--#include file="inc/Dashboard_Renew_menu.asp" -->
    </div>
    <div id="dashboard_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_menu.asp" -->
    </div>
    <form id="form1" runat="server">
    <div id="main-content">
        <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </cc1:ToolkitScriptManager>
        <div id="main-content-inner">
            <div class="valid_box" runat="server" id="success" visible="false">
                <asp:Label ID="lbl_success" runat="server"></asp:Label>
            </div>
            <div class="error_box" runat="server" id="error" visible="false">
                <asp:Label ID="lbl_error" runat="server"></asp:Label>
            </div>
            <div class="stepmenu">
                <ul>
                    <ul>
                        <li><a href="organization_information_ren.aspx"><span>Step
                            <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" /></span> Organization
                            Information</a></li>
                        <li id="legal" runat="server"><a href="legal_information_ren.aspx" class="current"><span
                            class="active">Step<asp:Label ID="lbl_legal" runat="server" Text="2" CssClass="deactive" /></span>
                            Legal Information</a></li>
                        <li><a href="financial_information_ren.aspx"><span>Step<asp:Label ID="lbl_finance" runat="server"
                            Text="3" CssClass="deactive" /></span> Financial Information</a></li>
                        <li><a href="Vendor_documents_ren.aspx"><span>Step
                            <asp:Label ID="lbl_original" runat="server" Text="4" CssClass="deactive" /></span>
                            Original Documents</a></li>
                    </ul>
                </ul>
            </div>
            <div class="clear">
            </div>
            <div class="content-grid">
                <fieldset id="fieldset_Auth_Dist_Details" runat="server" visible="false">
                    <legend>Authorized Distributor Details</legend>
                    <table width="100%" border="0" cellspacing="0" cellpadding="2">
                        <tr>
                            <td colspan="2" align="left" valign="top">
                                <div class="notes">
                                    Kindly fill the detail of Main Authorized Distributor
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td width="60%" valign="top" id="td_auth_distri_name" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="top">
                                            Name
                                        </td>
                                        <td width="60%" align="left" valign="top">
                                            <asp:TextBox ID="txt_auth_distri_name" runat="server" CssClass="width300" MaxLength="30"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteretxt_auth_distri_name" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_auth_distri_name" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr id="td_auth_distri_address" runat="server" visible="false">
                            <td width="60%" valign="top" id="td3" runat="server">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="top">
                                            Address
                                        </td>
                                        <td width="60%" align="left" valign="top">
                                            <asp:TextBox ID="txt_auth_distri_address" runat="server" TextMode="MultiLine" Height="57px"
                                                Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_auth_distri_address" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="40%" align="left" valign="top" id="td_auth_distri_state" runat="server"
                                visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="38%" align="right" valign="middle">
                                            State
                                        </td>
                                        <td width="61%" align="left" valign="middle">
                                            <asp:DropDownList ID="ddl_auth_distri_state" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_auth_distri_state_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Auth_Dist_city" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            City
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <div style="float: left; width: auto; margin-right: 3px;">
                                                <asp:UpdatePanel ID="updatepanel14" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="ddl_auth_distri_city" runat="server">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="ddl_auth_distri_state" EventName="SelectedIndexChanged" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top" id="td_Auth_Dist_Pincode" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="38%" align="right" valign="middle">
                                            Pin Code
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_auth_distri_code" runat="server" CssClass="width200" MaxLength="8"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_auth_distri_name" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_auth_distri_code" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Auth_Dist_ContactPerson" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            Contact Person
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_auth_distri_contact_person" runat="server" CssClass="width200"
                                                MaxLength="30"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_auth_distri_contact_person" runat="server"
                                                FilterType="UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_auth_distri_contact_person"
                                                FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top" id="td_Auth_Dist_Designation" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="38%" align="right" valign="middle">
                                            Designation
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_auth_distri_desg" runat="server" CssClass="width200" MaxLength="30"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_auth_distri_desg" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_auth_distri_desg" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Auth_Dist_E_mail" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            E-mail ID
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_auth_distri_emailid" runat="server" CssClass="width200" MaxLength="150"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="Regular_txt_emailid" runat="server" ControlToValidate="txt_auth_distri_emailid"
                                                ErrorMessage="Please enter valid authorized distributor E-mail ID e.g. abc@xyz.com"
                                                ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Auth_Dist_Phone_No" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            Phone No
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_auth_distri_ph_no" runat="server" CssClass="width200" MaxLength="20"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_auth_distri_ph_no" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_auth_distri_ph_no" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top" id="td_Auth_Dist_Fax_No" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="38%" align="right" valign="middle">
                                            Fax No
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_auth_distri_fax_no" runat="server" CssClass="width200" MaxLength="20"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_auth_distri_fax_no" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_auth_distri_fax_no" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset id="fieldset_Sister_Manufacturing" runat="server" visible="false">
                    <legend>Associated / Sister Manufacturing / sub- contracting / Trading Details</legend>
                    <table width="100%" border="0" cellspacing="0" cellpadding="2">
                        <tr>
                            <td colspan="2" align="left" valign="top">
                                <div class="notes">
                                    Kindly fill the detail of Associated / Sister company
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td width="60%" valign="top" id="td_Sister_Manu_name" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="top">
                                            Name
                                        </td>
                                        <td width="60%" align="left" valign="top">
                                            <asp:TextBox ID="txt_associated_name" runat="server" CssClass="width300" MaxLength="30"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_associated_name" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="40%" align="left" valign="top" id="td1" runat="server" visible="false">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td width="60%" valign="top" id="td_associated_address" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="top">
                                            Address
                                        </td>
                                        <td width="60%" align="left" valign="top">
                                            <asp:TextBox ID="txt_associated_address" runat="server" TextMode="MultiLine" Height="57px"
                                                Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_associated_address" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="left" valign="top" id="td_Sister_Manu_State" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr style="Height:57px;">
                                        <td width="40%" align="right" valign="top">
                                            State
                                        </td>
                                        <td width="60%" align="left" valign="top">
                                            <asp:DropDownList ID="ddl_associated_state" runat="server" OnSelectedIndexChanged="ddl_associated_state_SelectedIndexChanged"
                                                AutoPostBack="True">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Sister_Manu_City" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            City
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <div style="float: left; width: auto; margin-right: 3px;">
                                                <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="ddl_associated_city" runat="server">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="ddl_associated_state" EventName="SelectedIndexChanged" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top" id="td_Sister_Manu_Pincode" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="38%" align="right" valign="middle">
                                            Pin Code
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_associated_pin_code" runat="server" CssClass="width200" MaxLength="8"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_associated_pin_code" runat="server"
                                                FilterType="UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_associated_pin_code"
                                                FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Sister_Manu_Contactperson" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            Contact Person
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_associated_contact_person" runat="server" CssClass="width200"
                                                MaxLength="30"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_associated_contact_person" runat="server"
                                                FilterType="UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_associated_contact_person"
                                                FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top" id="td_Sister_Manu_designation" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="38%" align="right" valign="middle">
                                            Designation
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_associated_desg" runat="server" CssClass="width200" MaxLength="30"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_associated_desg" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_associated_desg" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Sister_Manu_Email" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            E-mail ID
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_associated_emailid" runat="server" CssClass="width200" MaxLength="150"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_associated_emailid"
                                                ErrorMessage="Enter valid Associated Email ID e.g. abc@xyz.com" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" id="td_Sister_Manu_Phone" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="40%" align="right" valign="middle">
                                            Phone No
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_associated_ph_no" runat="server" CssClass="width200" MaxLength="20"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_associated_ph_no" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_associated_ph_no" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td valign="top" id="td_Sister_Manu_faxno" runat="server" visible="false">
                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                    <tr>
                                        <td width="38%" align="right" valign="middle">
                                            Fax No
                                        </td>
                                        <td width="60%" align="left" valign="middle">
                                            <asp:TextBox ID="txt_associated_fax_no" runat="server" CssClass="width200" MaxLength="20"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_associated_fax_no" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<>" TargetControlID="txt_associated_fax_no" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset id="fieldset_Company_Firm" runat="server" visible="false">
                    <legend>Company / Firm Details</legend>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="2" align="left" valign="top">
                                <div class="notes">
                                    Kindly fill the detail of Licenses / Certificate as Licence / Certificate Name -
                                    Number - Registration Date - Expiry Date.
                                </div>
                            </td>
                        </tr>
                        <tr id="tr_company_reg_with" runat="server" visible="false">
                            <td width="30%" align="right" valign="top">
                                Company / Firm Registered with<span class="star">*</span>
                            </td>
                            <td width="70%" align="left" valign="top">
                                <asp:DropDownList ID="ddl_company_reg_with" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ControlToValidate="ddl_company_reg_with" ID="RequiredFieldValidator17"
                                    runat="server" ErrorMessage="Company/Firm registered with" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_factory_license" runat="server" visible="false">
                            <td align="right" valign="top">
                                Factory License Details (For Manufacturer)<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_factory_License" runat="server" TextMode="MultiLine" Height="57px"
                                    Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_factory_License" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_factory_License" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_factory_License" ID="RequiredFieldValidator18"
                                    runat="server" ErrorMessage="Factory License Details" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_shops_and_Establishment" runat="server" visible="false">
                            <td align="right" valign="top">
                                Shop’s &amp; Establishment certificate details (For Traders/Stockiest)<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_shop_establish_certifi" runat="server" TextMode="MultiLine"
                                    Height="57px" Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_shop_establish_certifi" runat="server"
                                    FilterType="UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_shop_establish_certifi"
                                    FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_shop_establish_certifi" ID="RequiredFieldValidator26"
                                    runat="server" ErrorMessage="Shop’s & Establishment certificate details" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_Labor_Commissioner" runat="server" visible="false">
                            <td align="right" valign="top">
                                Labor Commissioner Certificate Details<br />
                                (In case of Labour Job)<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_Labor_Commissioner" runat="server" TextMode="MultiLine" Height="57px"
                                    Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_Labor_Commissioner" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_Labor_Commissioner" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_Labor_Commissioner" ID="RequiredFieldValidator19"
                                    runat="server" ErrorMessage="Labor Commissioner Certificate Details" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_Drug_License" runat="server" visible="false">
                            <td align="right" valign="top">
                                Drug License Details<br />
                                ( In case of Drug Manufacture)<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_Drug_License_Details" runat="server" TextMode="MultiLine" Height="57px"
                                    Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_Drug_License_Details" runat="server"
                                    FilterType="UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_Drug_License_Details"
                                    FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_Drug_License_Details" ID="RequiredFieldValidator20"
                                    runat="server" ErrorMessage="Drug License Details" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_PWD_Electrical" runat="server" visible="false">
                            <td align="right" valign="top">
                                PWD Electrical Contractor License<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_PWD_Electrical" runat="server" TextMode="MultiLine" Height="57px"
                                    Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_PWD_Electrical" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_PWD_Electrical" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_PWD_Electrical" ID="RequiredFieldValidator21"
                                    runat="server" ErrorMessage="PWD Electrical Contractor License" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_reg_certifi" runat="server" visible="false">
                            <td align="right" valign="top">
                                Registration Certificate of Inspectorate<br />
                                of Boiler<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_reg_certifi" runat="server" TextMode="MultiLine" Height="57px"
                                    Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_reg_certifi" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_reg_certifi" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_reg_certifi" ID="RequiredFieldValidator22"
                                    runat="server" ErrorMessage="Registration Certificate of Inspectorate of Boiler"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_reg_certi_insp" runat="server" visible="false">
                            <td align="right" valign="top">
                                Registration Certificate of Inspectorate of Explosive<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_reg_certi_insp_of_explosive" runat="server" TextMode="MultiLine"
                                    Height="57px" Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_reg_certi_insp_of_explosive" runat="server"
                                    FilterType="UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_reg_certi_insp_of_explosive"
                                    FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_reg_certi_insp_of_explosive" ID="RequiredFieldValidator23"
                                    runat="server" ErrorMessage="Registration Certificate of Inspectorate of Explosive"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_List_of_Plant_machi" runat="server" visible="false">
                            <td align="right" valign="top">
                                List of Plant &amp; Machineries<br />
                                (in case of Manufacture)<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_List_of_Plant" runat="server" TextMode="MultiLine" Height="57px"
                                    Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_List_of_Plant" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_List_of_Plant" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_List_of_Plant" ID="RequiredFieldValidator24"
                                    runat="server" ErrorMessage="List of Plant & Machineries" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr id="tr_Transport_Facilities" runat="server" visible="false">
                            <td align="right" valign="top">
                                Transport Facilities for delivery &amp; collection of goods<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_Transport_Facilities" runat="server" TextMode="MultiLine" Height="57px"
                                    Width="315px" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_Transport_Facilities" runat="server"
                                    FilterType="UppercaseLetters,LowercaseLetters" InvalidChars="<>" TargetControlID="txt_Transport_Facilities"
                                    FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ControlToValidate="txt_Transport_Facilities" ID="RequiredFieldValidator25"
                                    runat="server" ErrorMessage="Transport Facilities for delivery & collection of goods"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <table width="100%" border="0" cellspacing="0" cellpadding="5">
                    <tr>
                        <td colspan="2" align="center" valign="middle">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                HeaderText="Below fields are mandatory to process your application" ShowSummary="False" />
                            <asp:Button ID="btn_submit" runat="server" Text="Save and Continue" CssClass="button"
                                OnClick="btn_submit_Click" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    </form>
    <!--#include file="inc/footer.asp" -->
</body>
</html>
