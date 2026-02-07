<%@ Page Title="Vendor Details Verification" Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master"
    AutoEventWireup="true" CodeFile="Vendor_Details.aspx.cs" Inherits="Publish_MDL_E_Vendor_control_Vendor_Details" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Vendor List :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>
    <!-- according menu -->
    <script type="text/javascript" src="../js/according.js"></script>
    <script type="text/javascript" src="../js/datepicker.js"></script>
    <!-- according menu -->
      <style type="text/css">
        .width320 { width:470px;height:110px; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="scp1" runat="server">
    </asp:ScriptManager>
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <fieldset>
                    <legend>Company / Firm Details</legend>
                    <table width="100%" border="0" cellpadding="5" cellspacing="0">
                        <tr id="tr_Vendor_Name" visible="false" runat="server">
                            <td width="30%" align="right" valign="middle">
                                Vendor Name :
                            </td>
                            <td width="70%" align="left" valign="middle">
                                <asp:Label ID="lbl_vendor_name" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_vendor_type" visible="false" runat="server">
                            <td align="right" valign="middle">
                                Vendor Type :
                            </td>
                            <td colspan="3" align="left" valign="middle">
                                <asp:Label ID="lbl_vendor_type" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_Nature_of_Business" visible="false" runat="server">
                            <td align="right" valign="middle">
                                Nature of Business :
                            </td>
                            <td align="left" valign="middle">
                                <asp:Label ID="lbl_nature_business" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_Typ_of_Industry" visible="false" runat="server">
                            <td align="right" valign="middle">
                                Type of Industry :
                            </td>
                            <td align="left" valign="middle">
                                <asp:Label ID="lbl_type_Industry" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_Directors" runat="server" visible="false">
                            <td align="right" valign="middle">
                                Names of Directors :
                            </td>
                            <td align="left" valign="middle">
                                <asp:Label ID="lbl_name_of_director" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_Date_commencement_business" runat="server" visible="false">
                            <td align="right" valign="middle">
                                Date of commencement of business :
                            </td>
                            <td align="left" valign="top">
                                <asp:Label ID="lbl_date_comm_business" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_Proprietors" runat="server" visible="false">
                            <td align="right" valign="top">
                                Names of Proprietors :
                            </td>
                            <td align="left" valign="middle">
                                <asp:Label ID="lbl_name_Proprietors" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_Partners" runat="server" visible="false">
                            <td align="right" valign="top">
                                Names of Partners :
                            </td>
                            <td align="left" valign="middle">
                                <asp:Label ID="lbl_name_Partners" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_company_firm" runat="server" visible="false">
                            <td align="right" valign="top">
                                Company / Firm Registered with major :
                            </td>
                            <td align="left" valign="top">
                                <asp:Label ID="lbl_company_firm" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_Indian_Representative" runat="server" visible="false">
                            <td align="right" valign="top">
                                Name of Your Indian Representative :
                            </td>
                            <td align="left" valign="top">
                                <asp:Label ID="lbl_Indian_Representative" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_item_manufacture" runat="server" visible="false">
                            <td align="right" valign="middle">
                                Product of supply for which registration Sought :   
                            </td>
                            <td align="left" valign="middle">
                                <asp:Label ID="lbl_item_manufacture" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_service_reg_sought" runat="server" visible="false">
                            <td align="right" valign="middle">
                                Service for which registration sought :
                            </td>
                            <td align="left" valign="middle">
                                <asp:Label ID="lbl_service_reg_sought" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:HiddenField ID="hfUserEmailID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                &nbsp;
                            </td>
                        </tr>
                        <tr id="tr_showFormReceivedDiscrepancy" runat="server" visible="false">
                            <td align="right" valign="top">
                                Form Received Discrepancy :
                            </td>
                            <td>
                                <asp:Label ID="lblFormReceivedDiscrepancy" runat="server" Font-Bold="True">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_FormReceived" runat="server" class="width130">
                            <td colspan="2" align="center" valign="middle">
                                <p align="center">
                                    <asp:Button ID="btnFormReceived" runat="server" Text="Form Received" class="button width88"
                                        Width="226px" OnClick="btnFormReceived_Click" />
                                    <asp:Button ID="btnFormReceivedDiscrepancy" runat="server" Text="Discrepancy" class="button width88"
                                        Width="226px" OnClick="btnFormReceivedDiscrepancy_Click" />
                                </p>
                            </td>
                        </tr>
                        <tr id="tr_FormReceivedDiscrepancy" runat="server" visible="false">
                            <td align="right" valign="top">
                                Form Received Discrepancy<span class="star">*</span>
                            </td>
                            <td align="left" valign="top">
                                <asp:TextBox ID="txt_FormReceivedDiscrepancy" runat="server" class="width320" cols="150"
                                    Rows="3" TextMode="MultiLine"></asp:TextBox>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_FormReceivedDiscrepancy"
                                    ErrorMessage="Describe the Discrepancy about Form Received" Display="Dynamic"
                                    SetFocusOnError="true" ValidationGroup="FormReceivedDiscrepancy"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_FormReceivedDiscrepancy" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <br />
                                <asp:Button ID="btn_FormReceivedDiscrepancySubmit" runat="server" Text="Submit" class="button width88"
                                    OnClick="btn_FormReceivedDiscrepancySubmit_Click" ValidationGroup="FormReceivedDiscrepancy" />
                                <asp:Button ID="btn_FormReceivedDiscrepancyCancel" runat="server" Text="Cancel" class="button width88"
                                    OnClick="btn_FormReceivedDiscrepancyCancel_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset id="fieldset_Factory_Details" runat="server" visible="false">
                    <legend>Action</legend>
                    <table width="100%" border="0" cellspacing="0" cellpadding="2">
                        <tr>
                            <td colspan="2">
                                <div class="notes">
                                    Vendor Verification Process
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr id="tr_Appointment" runat="server" class="width130" visible="false">
                            <td width="30%">
                                Make an Appointment<span class="star">*</span>
                            </td>
                            <td width="40%">
                                <asp:TextBox ID="txtAppointment" runat="server" class="width170" OnTextChanged="txtAppointment_TextChanged"
                                    AutoPostBack="true"></asp:TextBox>
                                <cc1:CalendarExtender ID="cal_business" runat="server" TargetControlID="txtAppointment"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <asp:RequiredFieldValidator ID="Required_txt_date_comm_business" runat="server" ControlToValidate="txtAppointment"
                                    ErrorMessage="Please Enter Appointment Date" Display="Dynamic" SetFocusOnError="true"
                                    ValidationGroup="Appointment"></asp:RequiredFieldValidator>
                                <asp:Button ID="btnAppointment" runat="server" Text="Submit" class="button width88"
                                    OnClick="btnAppointment_Click" ValidationGroup="Appointment" />
                            </td>
                             <td width="30%">
                                 <asp:Button ID="btn_Cancel" runat="server" Text="Cancel" class="button width88" Visible="false"
                                        Width="226px" OnClick="btn_Cancel_Click" />
                            </td>
                        </tr>
                        <tr id="tr_AppointmentDate" runat="server" visible="false">
                            <td width="30%">
                                Appointment Date
                            </td>
                            <td width="40%">
                                <asp:Label ID="lblAppointmentDate" runat="server" Font-Bold="True"></asp:Label>
                            </td>

                            <td width="30%">
                                <asp:Button ID="btn_EditAppointmentDate" runat="server" Text="Edit" class="button width88"
                                        Width="226px" OnClick="btn_EditAppointmentDate_Click" />
                            </td>
                        </tr>
                       
                        <tr id="tr_StatusDocumentVerified" runat="server" class="width130" visible="false">
                            <td width="30%">
                                Document Verified Status
                            </td>
                            <td width="70%">
                                <asp:Label ID="lbl_StatusDocumentVerified" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_showDocumentsVerifiedDiscrepancy" runat="server" visible="false">
                            <td width="30%">
                                Documents Verified Discrepancy
                            </td>
                            <td width="70%">
                                <asp:Label ID="lblDocumentsVerifiedDiscrepancy" runat="server" Font-Bold="True">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_DocumentVerified" runat="server" visible="false">
                            <td width="30%">
                                Documents Verified by SR & R Department<span class="star">*</span>
                            </td>
                            <td width="70%">
                                <asp:Button ID="btn_DocumentVerifiedYes" runat="server" Text="Yes" class="button width88"
                                    OnClick="btn_DocumentVerifiedYes_Click" />
                                <asp:Button ID="btn_DocumentVerifiedNo" runat="server" Text="No" class="button width88"
                                    OnClick="btn_DocumentVerifiedNo_Click" />
                            </td>
                        </tr>
                        <tr id="tr_DocumentVerifiedDiscrepancy" runat="server" visible="false">
                            <td width="30%">
                                Documents Verified Discrepancy<span class="star">*</span>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_DocumentsVerifiedDiscrepancy" runat="server" class="width320"
                                    cols="150" Rows="3" TextMode="MultiLine"></asp:TextBox>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_DocumentsVerifiedDiscrepancy"
                                    ErrorMessage="Describe the Discrepancy about Document Verify" Display="Dynamic"
                                    SetFocusOnError="true" ValidationGroup="DocumentVerifyDiscrepancy"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_DocumentsVerifiedDiscrepancy" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <br />
                                <asp:Button ID="btn_DocumentsVerifiedDiscrepancySubmit" runat="server" Text="Submit"
                                    class="button width88" OnClick="btn_DocumentsVerifiedDiscrepancySubmit_Click"
                                    ValidationGroup="DocumentVerifyDiscrepancy" />
                                <asp:Button ID="btn_DocumentsVerifiedDiscrepancyCancel" runat="server" Text="Cancel"
                                    class="button width88" OnClick="btn_DocumentsVerifiedDiscrepancyCancel_Click" />
                            </td>
                        </tr>
                    
                        <tr id="tr_StatusVendorAuthorization" runat="server" class="width130" visible="false">
                            <td width="30%">
                                Vendor Authorization Status
                            </td>
                            <td width="70%">
                                <asp:Label ID="lbl_StatusVendorAuthorization" runat="server" Font-Bold="True"></asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_showVendorAuthorizationDiscrepancy" runat="server" visible="false">
                            <td width="30%">
                                Vendor Authorization Discrepancy
                            </td>
                            <td width="70%">
                                <asp:Label ID="lblVendorauthorizationDiscrepancy" runat="server" Font-Bold="True">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="tr_VendorAuthorization" runat="server" visible="false">
                            <td width="30%">
                                Vendor authorization Done<span class="star">*</span>
                            </td>
                            <td width="70%">
                                <asp:Button ID="btn_VendorauthorizationYes" runat="server" Text="Yes" class="button width88"
                                    OnClick="btn_VendorauthorizationYes_Click" />
                                <asp:Button ID="btn_VendorauthorizationNo" runat="server" Text="No" class="button width88"
                                    OnClick="btn_VendorauthorizationNo_Click" />
                            </td>
                        </tr>
                        <tr id="tr_VendorauthorizationDiscrepancy" runat="server" visible="false">
                            <td width="30%">
                                Vendor Authorization Discrepancy<span class="star">*</span>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_VendorauthorizationDiscrepancy" runat="server" class="width320"
                                    cols="150" Rows="3" TextMode="MultiLine"></asp:TextBox>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_VendorauthorizationDiscrepancy"
                                    ErrorMessage="Describe the Discrepancy about Vendor Authorization" Display="Dynamic"
                                    SetFocusOnError="true" ValidationGroup="VendorAuthorizationDiscrepancy"></asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_VendorauthorizationDiscrepancy" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <br />
                                <asp:Button ID="btn_VendorauthorizationDiscrepancySubmit" runat="server" Text="Submit"
                                    class="button width88" OnClick="btn_VendorauthorizationDiscrepancySubmit_Click"
                                    ValidationGroup="VendorAuthorizationDiscrepancy" />
                                <asp:Button ID="btn_VendorauthorizationDiscrepancyCancel" runat="server" Text="Cancel"
                                    class="button width88" OnClick="btn_VendorauthorizationDiscrepancyCancel_Click" />
                            </td>
                        </tr>
                    </table>
                    <table id="tbl_VendorCode" runat="server" visible="false" width="100%" border="0"
                        cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="2" align="center" valign="middle">
                                <p align="center">
                                    <asp:Button ID="btnVendorCode" runat="server" Text="Create Vendor Code" class="button width88"
                                        OnClick="btnVendorCode_Click" Width="200px" />
                                </p>
                            </td>
                        </tr>
                    </table>
                    <asp:HiddenField ID="hf_Renewal_Status" runat="server"/>
                </fieldset>
            </div>
        </div>
    </div>
</asp:Content>
