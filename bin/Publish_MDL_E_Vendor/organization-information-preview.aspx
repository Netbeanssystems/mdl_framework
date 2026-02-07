<%@ Page Language="C#" AutoEventWireup="true" CodeFile="organization-information-preview.aspx.cs"
    Title="Organization Information :: Vendor Registration :: Mazagon Dock Limited" Inherits="Publish_MDL_E_Vendor_organization_information_preview" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Organization Information :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script src="js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <!-- according menu -->

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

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


            <div id="main-content-inner" style="width: 960px;">
                <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
                </cc1:ToolkitScriptManager>
                <div class="stepmenu">
                    <ul>
                        <li><a href="organization-information-preview.aspx" class="current"><span class="active">Step
                        <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" /></span> Organization
                        Information</a></li>
                        <li id="legal" runat="server"><a href="legal-information-preview.aspx"><span>Step
                        <asp:Label ID="lbl_legal" runat="server" Text="2" CssClass="deactive" /></span>
                            Legal Information</a></li>
                        <li><a href="financial-information-preview.aspx"><span>Step
                        <asp:Label ID="lbl_finance" runat="server" Text="3" CssClass="deactive" /></span>
                            Financial Information</a></li>
                        <li><a href="vendor-documents-preview.aspx"><span>Step
                        <asp:Label ID="lbl_original" runat="server" Text="4" CssClass="deactive" /></span>
                            Original Documents</a></li>
                    </ul>
                </div>
                <div class="clear">
                </div>
                <div class="content-grid">
                    <br />
                    <asp:Label ID="lbl_message" runat="server" Visible="false"></asp:Label>
                    <fieldset>
                        <legend>Company / Firm Details</legend>
                        <table width="100%" border="0" cellpadding="5" cellspacing="0">
                            <tr id="tr_Vendor_Name" visible="false" runat="server">
                                <td width="30%" align="right" valign="middle">Vendor Name :
                                </td>
                                <td width="70%" align="left" valign="middle">
                                    <asp:Label ID="lbl_vendor_name" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_vendor_type" visible="false" runat="server">
                                <td align="right" valign="middle">Vendor Type :
                                </td>
                                <td colspan="3" align="left" valign="middle">
                                    <asp:Label ID="lbl_vendor_type" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_DPSU_registered_vendor" runat="server">
                                <td align="right" valign="middle">DPSU / Renew Registered Vendor:
                                </td>
                                <td colspan="3" align="left" valign="middle">
                                    <asp:Label ID="lbl_DPSU_vendor" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Nature_of_Business" visible="false" runat="server">
                                <td align="right" valign="middle">Nature of Business :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_nature_business" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Typ_of_Industry" visible="false" runat="server">
                                <td align="right" valign="middle">Type of Company :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_type_Industry" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Directors" runat="server" visible="false">
                                <td align="right" valign="middle">Names of Directors :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_name_of_director" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Date_commencement_business" runat="server" visible="false">
                                <td align="right" valign="middle">Date of commencement of business :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_date_comm_business" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Proprietors" runat="server" visible="false">
                                <td align="right" valign="top">Names of Proprietors :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_name_Proprietors" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Partners" runat="server" visible="false">
                                <td align="right" valign="top">Names of Partners :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_name_Partners" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_company_firm" runat="server" visible="false">
                                <td align="right" valign="top">Company / Firm Registered with major
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_company_firm" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Indian_Representative" runat="server" visible="false">
                                <td align="right" valign="top">Name of Your Indian Representative
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_Indian_Representative" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_item_manufacture" runat="server" visible="false">
                                <td align="right" valign="middle">Product of supply for<br />
                                    which registration Sought :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_item_supply" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_service_reg_sought" runat="server" visible="false">
                                <td align="right" valign="middle">Service for which<br />
                                    registration sought :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_service_reg_sought" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_MSME_sts" runat="server" visible="true">
                                <td align="right" valign="middle">MSME Registered :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_MSME_status" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_category" runat="server" visible="true">
                                <td align="right" valign="middle">MSME category:
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_MSME_cat" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_scst_Sts" runat="server" visible="true">
                                <td align="right" valign="middle">Owner belongs to SC/ST
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_SCST_owner" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset id="fieldset_reg_office" runat="server" visible="true">
                        <legend>Registered Office Details</legend>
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
                                            <td width="40%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_office_address" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="td_reg_office_Country" runat="server"
                                    visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Country :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_Country" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_reg_office_State" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">State :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_state" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_reg_office_City" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">City :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_city" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="tr_reg_office_Pincode" runat="server" visible="true">
                                <td valign="top">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Pin Code :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_pincode" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="40%" align="right" valign="middle">Contact Person :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_contactperson" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_reg_office_designation" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Designation :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_designation" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="tr_reg_office_email" runat="server" visible="true">
                                <td valign="top">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">E-mail ID :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_email" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_reg_office_faxno" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Fax No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Office_Faxno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_reg_office_Phoneno" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_phoneno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_reg_office_mobile_no" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Mobile No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_office_mobile_no" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="40%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_Factory_address" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="td_Factory_country" runat="server"
                                    visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Country :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_country" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_factory_State" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">State :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_state" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_factory_City" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">City :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_city" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="tr_Factory_pincode" runat="server" visible="true">
                                <td valign="top">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Pin Code :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_pincode" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="40%" align="right" valign="middle">Contact Person :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_contact_person" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Factory_Designation" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Designation :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_designation" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="tr_Factory_E_mail_ID" runat="server" visible="true">
                                <td valign="top">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">E-mail ID :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_email" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Factory_Fax_No" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Fax No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_Faxno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Factory_phoneno" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_phoneno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Factory_mobile_no" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Mobile No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Factory_mobile_no" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </fieldset>


                    <fieldset id="fieldset_Sales_Office" runat="server" visible="false">
                        <legend>Sales Office / Correspondence Sales Office / Correspondence Details </legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="2">
                            <tr>
                                <td colspan="2" align="left" valign="top">
                                    <div class="notes">
                                        Kindly fill the details of Sales Office
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td width="60%" valign="top" id="td_sales_office_address" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_sale_office_address" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="td_sales_office_country" runat="server"
                                    visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Country :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_country" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_sales_office_state" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">State :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sales_office_state" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_sales_office_City" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">City :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Office_city" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_sales_office_Pin_Code" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Pin Code :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_pincode" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="40%" align="right" valign="middle">Contact Person :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_Contactperson" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_sales_office_Designation" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Designation :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_designation" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_sales_office_email_id" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">E-mail ID :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_email" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_sales_office_Faxno" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Fax No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_faxno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_sales_office_phoneno" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_phoneno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_sales_office_mobile_no" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Mobile No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_sale_office_mobile_no" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="38%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_Warehouse_address" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="38%" align="left" valign="top" id="td_godown_Country" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Country :
                                            </td>
                                            <td width="62%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_Country" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_godown_State" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">State :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_warehouse_state" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_godown_City" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">City :
                                            </td>
                                            <td width="62%" align="left" valign="middle">
                                                <asp:Label ID="lbl_warehouse_city" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_godown_Pincode" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Pin Code :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_pincode" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="38%" align="right" valign="middle">Contact Person :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_contatperoson" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_godown_Contact_Designation" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Designation :
                                            </td>
                                            <td width="62%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_designation" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_godown_Contact_E_mail_ID" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">E-mail ID :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_email" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_godown_Contact_Fax_No" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Fax No :
                                            </td>
                                            <td width="62%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_faxno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_godown_Contact_Phone_No" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_phoneno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_godown_Contact_mobile_No" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Mobile No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Warehouse_mobile_No" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="38%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_Sales_Services_name" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="38%" align="left" valign="top" id="td_Sales_Services_Country" runat="server"
                                    visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Country :
                                            </td>
                                            <td width="62%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_country" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sales_Services_State" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">State :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_state" runat="server" Font-Bold="True"></asp:Label>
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
                                                <asp:Label ID="lbl_Sales_Services_city" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sales_Services_Pincode" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Pin Code :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_pincode" runat="server" Font-Bold="True"></asp:Label>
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
                                            <td width="38%" align="right" valign="middle">Contact Person :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_contactperson" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Sales_Services_Designation" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Designation :
                                            </td>
                                            <td width="62%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_designation" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sales_Services_Email_id" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">E-mail ID :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_email" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Sales_Services_faxno" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Fax No :
                                            </td>
                                            <td width="62%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_faxno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="td_Sales_Services_Phoneno" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_phoneno" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="td_Sales_Services_Mobile_no" runat="server" visible="true">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Mobile No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_Sales_Services_mobile_no" runat="server" Font-Bold="True"></asp:Label>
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
                                <p align="center">
                                    <a href="legal-information-preview.aspx" id="hrf_legal" runat="server" class="button"
                                        visible="false">Next</a> <a href="financial-information-preview.aspx" id="hrf_fincial" runat="server"
                                            class="button" visible="false">Next</a>

                                    &nbsp;&nbsp;&nbsp; <a href="organization_information.aspx"
                                        class="button">Edit</a>

                                    &nbsp;&nbsp;&nbsp; <a href="success.aspx"
                                        class="button">Save & Submit</a>

                                </p>
                            </td>
                        </tr>
                    </table>
                    <asp:HiddenField ID="hf_trader" runat="server" />
                </div>
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
