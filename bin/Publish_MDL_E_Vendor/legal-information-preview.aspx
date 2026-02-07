<%@ Page Language="C#" AutoEventWireup="true" CodeFile="legal-information-preview.aspx.cs" Title="Legal Information :: Vendor Registration :: Mazagon Dock Limited" Inherits="Publish_MDL_E_Vendor_legal_information_preview" %>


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

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <!-- according menu -->

    <script type="text/javascript" src="../js/according.js"></script>

    <script type="text/javascript" src="../js/datepicker.js"></script>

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
    <form id="form1" runat="server">
        <div id="main-content">
            <br />
            <div style="float: right; color: black;">
                Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
            </div>
            <br />



            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div id="main-content-inner" style="width: 960px;">
                <div class="stepmenu">
                    <ul>
                        <ul>
                            <li><a href="organization-information-preview.aspx"><span>Step
                            <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" /></span> Organization
                            Information</a></li>
                            <li id="legal" runat="server"><a href="legal-information-preview.aspx" class="current"><span
                                class="active">Step<asp:Label ID="lbl_legal" runat="server" Text="2" CssClass="deactive" /></span>
                                Legal Information</a></li>
                            <li><a href="financial-information-preview.aspx"><span>Step<asp:Label ID="lbl_finance" runat="server"
                                Text="3" CssClass="deactive" /></span> Financial Information</a></li>
                            <li><a href="vendor-documents-preview.aspx"><span>Step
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
                                            <td width="40%" align="right" valign="top">Name :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_auth_distri_name" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="td3" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle"></td>
                                            <td width="61%" align="left" valign="middle"></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td width="60%" valign="top" id="td_auth_distri_address" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_auth_distri_address" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="td_auth_distri_state" runat="server"
                                    visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">State :
                                            </td>
                                            <td width="61%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_state" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Auth_Dist_city" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">City :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <div style="float: left; width: auto; margin-right: 3px;">
                                                    <asp:Label ID="lbl_auth_distri_city" runat="server" Font-Bold="true"></asp:Label>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Auth_Dist_Pincode" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Pin Code :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_code" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Auth_Dist_ContactPerson" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Contact Person :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_contact_person" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Auth_Dist_Designation" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Designation
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_desg" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Auth_Dist_E_mail" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">E-mail ID :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_emailid" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Auth_Dist_Fax_No" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Fax No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_fax_no" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Auth_Dist_Phone_No" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_ph_no" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>

                                <td valign="top" id="td_Auth_Dist_Mobile_No" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Mobile No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_auth_distri_Moble_no" runat="server" Font-Bold="true"></asp:Label>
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
                                            <td width="40%" align="right" valign="top">Name :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_associated_name" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="td1111" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle"></td>
                                            <td width="61%" align="left" valign="middle"></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td width="60%" valign="top" id="td_associated_address" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_associated_address" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="td_Sister_Manu_State" runat="server"
                                    visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">State :
                                            </td>
                                            <td width="61%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_state" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sister_Manu_City" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">City :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <div style="float: left; width: auto; margin-right: 3px;">
                                                    <asp:Label ID="lbl_associated_city" runat="server" Font-Bold="true"></asp:Label>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Sister_Manu_Pincode" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Pin Code :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_pin_code" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sister_Manu_Contactperson" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Contact Person :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_contact_person" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Sister_Manu_designation" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Designation
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_desg" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sister_Manu_Email" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">E-mail ID :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_emailid" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Sister_Manu_faxno" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Fax No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_fax_no" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sister_Manu_Phone" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_ph_no" runat="server" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>

                                <td valign="top" id="td_Sister_Manu_Mobile_no" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Mobile No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_associated_mobile_no" runat="server" Font-Bold="true"></asp:Label>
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
                                <td width="30%" align="right" valign="top">Company / Firm Registered with :
                                </td>
                                <td width="70%" align="left" valign="top">
                                    <asp:Label ID="lbl_company_reg_with" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_factory_license" runat="server" visible="false">
                                <td width="30%" align="right" valign="top">Factory License Details :
                                </td>
                                <td width="70%" align="left" valign="top">
                                    <asp:Label ID="lbl_factory_License" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_shops_and_Establishment" runat="server" visible="true">
                                <td width="30%" align="right" valign="top">Shop’s &amp; Establishment certificate details :
                                </td>
                                <td width="70%" align="left" valign="top">
                                    <asp:Label ID="lbl_shop_establish_certifi" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Labor_Commissioner" runat="server" visible="true">
                                <td align="right" valign="top">Labor Commissioner Certificate Details :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_Labor_Commissioner" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Drug_License" runat="server" visible="false">
                                <td align="right" valign="top">Drug License Details :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_Drug_License_Details" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_PWD_Electrical" runat="server" visible="true">
                                <td align="right" valign="top">PWD Electrical Contractor License :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_PWD_Electrical" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_reg_certifi" runat="server" visible="true">
                                <td align="right" valign="top">Registration Certificate of Inspectorate<br />
                                    of Boiler :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_reg_certifi" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_reg_certi_insp" runat="server" visible="true">
                                <td align="right" valign="top">Registration Certificate of Inspectorate of Explosive :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_reg_certi_insp_of_explosive" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_List_of_Plant_machi" runat="server" visible="true">
                                <td align="right" valign="top">List of Plant &amp; Machineries :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_List_of_Plant" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Transport_Facilities" runat="server" visible="true">
                                <td align="right" valign="top">Transport Facilities for delivery &amp; collection of goods :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_Transport_Facilities" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="2" align="center" valign="middle">
                                <p align="center">
                                    <a href="organization-information-preview.aspx" class="button">Previous</a>&nbsp;&nbsp;&nbsp;
                                <a href="financial-information-preview.aspx" class="button">Next</a>
                                    &nbsp;&nbsp;&nbsp; <a href="legal_information.aspx"
                                        class="button">Edit</a>
                                    &nbsp;&nbsp;&nbsp; <a href="success.aspx"
                                        class="button">Save & Submit</a>
                                </p>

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
