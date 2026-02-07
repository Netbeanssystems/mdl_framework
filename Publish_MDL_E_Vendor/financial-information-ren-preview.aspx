<%@ Page Language="C#" AutoEventWireup="true" CodeFile="financial-information-ren-preview.aspx.cs" Inherits="Publish_MDL_E_Vendor_financial_information_ren_preview" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Financial Information :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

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
        <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </cc1:ToolkitScriptManager>
        <div id="main-content">
            
    <br />
    <div style="float: right; color: black;">
        Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
    </div>
    <br />


            <div id="main-content-inner" style="width: 960px;">
                <div class="stepmenu">
                    <ul>
                        <li><a href="organization-information-ren-preview.aspx"><span>Step
                        <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" /></span> Organization
                        Information</a></li>

                        <li><a href="financial-information-ren-preview.aspx" class="current"><span class="active">Step
                        <asp:Label ID="lbl_finance" runat="server" Text="2" CssClass="deactive" /></span>
                            Financial Information</a></li>
                        <li><a href="vendor-documents-ren-preview.aspx"><span>Step
                        <asp:Label ID="lbl_original" runat="server" Text="3" CssClass="deactive" /></span>
                            Original Documents</a></li>
                    </ul>
                </div>
                <div class="clear">
                </div>
                <div class="content-grid">
                    <fieldset id="fieldset_Registration_Details" runat="server" visible="false">
                        <legend>Registration Details </legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">

                            <tr id="tr_paid_up" runat="server" visible="false">
                                <td width="40%" align="right" valign="top">Paid UP/Invested capital :
                                </td>
                                <td width="60%" align="left" valign="top">
                                    <asp:Label ID="lbl_Paid_UP" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_pan_no" runat="server" visible="false">
                                <td width="21%" align="right" valign="middle">PAN No :
                                </td>
                                <td width="79%" align="left" valign="middle">
                                    <asp:Label ID="lbl_pan_no" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_vat" runat="server" visible="false">
                                <td align="right" valign="top">VAT :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_vat" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_cst" runat="server" visible="false">
                                <td align="right" valign="top">CST :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_cst" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Excise" runat="server" visible="false">
                                <td align="right" valign="top">Excise if applicable :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_Excise" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_service_tax" runat="server" visible="false">
                                <td align="right" valign="top">Service Tax :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_Service_Tax" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_GST" runat="server">
                                <td align="right" valign="top">GST :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_GST" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Previous_product" runat="server">
                                <td>
                                    <strong>Previous Product Detail.</strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                    <asp:GridView ID="Gv_Vendor_Old_Products" runat="server" AutoGenerateColumns="false"
                                        Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                                        Class="colored-table" Style="border-collapse: collapse;">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Products (HSN) / Services (SAC) Codes">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_product_old_HSN" runat="server" Width="90%" Text='<%#Eval("Product_HSN") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description of Products / Services">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_product_old_SAC_number" runat="server" Width="90%" Text='<%#Eval("Product_SAC_Number") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>

                            <tr id="tr_new_product" runat="server">
                                <td>
                                    <strong>New Product Detail.</strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                    <asp:GridView ID="Gv_Vendor_Products" runat="server" AutoGenerateColumns="false"
                                        Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                                        Class="colored-table" Style="border-collapse: collapse;">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Products (HSN) / Services (SAC) Codes">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_product_HSN" runat="server" Width="90%" Text='<%#Eval("Product_HSN") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description of Products / Services">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_product_SAC_number" runat="server" Width="90%" Text='<%#Eval("Product_SAC_Number") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset id="fieldset_Bank_Details" runat="server" visible="false">
                        <legend>Bank Details</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="2">
                            <tr>
                                <td width="60%" valign="top" id="tr_Bank_Name" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="top">Bank Name :
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:Label ID="lbl_Bank_Name" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="tr_Bank_Branch" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Branch :
                                            </td>
                                            <td width="61%" align="left" valign="middle">
                                                <asp:Label ID="lbl_branch" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_address" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="top">Address :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_bank_address" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_phoneno" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">Phone No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_bank_ph_no" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_type_account" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">Type of Account :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_type_of_account" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_type_ac_account" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">A/C Number :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_ac_number" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_micr_code" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">MICR Code No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_micr_no" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_rtgs_no" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right">RTGS No :
                                            </td>
                                            <td width="62%">
                                                <asp:Label ID="lbl_RTGS_no" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_neft_no" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle">NEFT No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_NEFT_no" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_IFS_no" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle">IFS No :
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:Label ID="lbl_IFS_no" runat="server" Font-Bold="True"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset id="fieldsetlast3year" runat="server" visible="true">
                        <legend id="le_turnover" runat="server">Last 3 years Annual turnover</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="tr_Bank_txt_year_1" runat="server" visible="false">
                                <td align="right" valign="middle">Year
                                <asp:Label ID="lbl_year_1" runat="server" Font-Bold="True"></asp:Label>
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_turnover_1" runat="server" Font-Bold="True"></asp:Label>&nbsp;
                                INR
                                </td>
                            </tr>
                            <tr id="tr_Bank_txt_year_2" runat="server" visible="false">
                                <td align="right" valign="middle">Year
                                <asp:Label ID="lbl_year_2" runat="server" Font-Bold="True"></asp:Label>
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_turnover_2" runat="server" Font-Bold="True"></asp:Label>&nbsp;
                                INR
                                </td>
                            </tr>
                            <tr id="tr_Bank_txt_year_3" runat="server" visible="false">
                                <td width="37%" align="right" valign="middle">Year
                                <asp:Label ID="lbl_year_3" runat="server" Font-Bold="True"></asp:Label>
                                    :
                                </td>
                                <td width="63%" align="left" valign="middle">
                                    <asp:Label ID="lbl_turnover_3" runat="server" Font-Bold="True"></asp:Label>&nbsp;
                                INR
                                </td>
                            </tr>

                            <%------%>
                            <tr id="tr_Bank_last2_year_1" runat="server" visible="false">
                                <td width="37%" align="right" valign="middle">Year
                                <asp:Label ID="lbl_last2_year_1" runat="server" Font-Bold="True"></asp:Label>
                                    :
                                </td>
                                <td width="63%" align="left" valign="middle">
                                    <asp:Label ID="lbl_last2_turnover_1" runat="server" Font-Bold="True"></asp:Label>&nbsp;
                                <span class="doller">US$ </span>
                                </td>
                            </tr>
                            <tr id="tr_Bank_last2_year_2" runat="server" visible="false">
                                <td align="right" valign="middle">Year
                                <asp:Label ID="lbl_last2_year_2" runat="server" Font-Bold="True"></asp:Label>
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_last2_turnover_2" runat="server" Font-Bold="True"></asp:Label>&nbsp;
                                <span class="doller">US$ </span>
                                </td>
                            </tr>
                            <tr id="tr_Bank_last2_year_3" runat="server" visible="false">
                                <td align="right" valign="middle">Year
                                <asp:Label ID="lbl_last2_year_3" runat="server" Font-Bold="True"></asp:Label>
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_last2_turnover_3" runat="server" Font-Bold="True"></asp:Label>&nbsp;
                                <span class="doller">US$ </span>
                                </td>
                            </tr>
                            <%-------%>
                            <tr id="tr_LossesIncurred" runat="server">
                                <td width="40%" align="right" valign="top">Losses incurred in LAST 3  FY : 
                                </td>
                                <td width="60%" align="left" valign="top">
                                    <asp:Label ID="lbl_losses" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                                <td align="right" valign="top"></td>
                            </tr>
                            <tr id="tr_Clarification" runat="server">
                                <td width="40%" align="right" valign="top">Clarification :</td>
                                <td width="60%" align="left" valign="top">
                                    <asp:Label ID="lbl_reason_loss" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_gross_block" runat="server">
                                <td align="right" valign="top">Gross Block of fixed assets in INR :
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_grass_block" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset id="fieldsetlast2year" runat="server" visible="false">
                        <legend>Last 2 years Annual turnover</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        </table>
                    </fieldset>
                    <fieldset id="fieldset_Digital_Sign_Details" visible="false" runat="server">
                        <legend>Digital Signature Details</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="tr_PKI_Based_Login" visible="false" runat="server">
                                <td width="20%" align="right" valign="middle">PKI Based Login :
                                </td>
                                <td width="36%" align="left" valign="middle">
                                    <asp:Label ID="lbl_PKI_Based_Login" runat="server" Font-Bold="True"></asp:Label>&nbsp;
                                </td>
                                <td width="18%" align="right" valign="middle">PKI Signature :
                                </td>
                                <td width="24%" align="left" valign="middle">
                                    <a id="anc_file" runat="server" target="_blank">
                                        <asp:Label ID="lbl_sign" runat="server" ForeColor="#6666FF" Font-Bold="True"></asp:Label></a>
                                </td>
                            </tr>
                            <tr id="tr_deg_cert" visible="false" runat="server">
                                <td align="right" valign="middle">Digital Certificate Serial No :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_DC_serial_no" runat="server" Font-Bold="True"></asp:Label>
                                </td>
                                <td align="right" valign="middle"></td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_msg" runat="server" ForeColor="Red" Font-Bold="True"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="2" align="center" valign="middle">
                                <p align="center">
                                    <a href="organization-information-ren-preview.aspx" id="hrf_fincial_1" runat="server" class="button"
                                        visible="false">Previous</a>  &nbsp;&nbsp;&nbsp; <a href="vendor-documents-ren-preview.aspx"
                                            class="button">Next</a>
                                    &nbsp;&nbsp;&nbsp; <a href="financial_information_ren.aspx"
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
