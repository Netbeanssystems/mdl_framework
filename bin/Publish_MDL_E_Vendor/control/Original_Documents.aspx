<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Original_Documents.aspx.cs"
    ValidateRequest="false" Inherits="Original_Documents" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Original Documents :: Vendor Registration :: Mazagon Dock Limited</title>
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

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <script type="text/javascript">
        $(document).ready(function(e) {

            $("#btn_Save_Continue").click(function(e) {

                var i = 0;
                $("#form1 input[type=text]").each(function() {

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

    <script type="text/javascript">
        $(document).ready(function() {
            $('#hdd_today').change(function() {
                var sel_date = $('#hdd_today').val();
                var follow_up_date = $('#txt_factory_licence').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d != '') {
                                alert('To date must be greater than Today');
                                $('#hdd_today').val('');
                            }
                        },
                        failure: function(msg) {

                            alert(msg.d);
                        }
                    });
                }
            });

        });
    </script>

    <script type="text/javascript">
        $(document).ready(function() {
            $('#txt_NSIC_cert').change(function() {
                var sel_date = $('#txt_NSIC_cert').val();
                var follow_up_date = $('#hdd_today').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d != '') {
                                alert('To date must be greater than Today');
                                $('#txt_NSIC_cert').val('');
                            }
                        },
                        failure: function(msg) {

                            alert(msg.d);
                        }
                    });
                }
            });

        });
    </script>

    <!-- according menu -->
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
        </cc1:ToolkitScriptManager>
        <div id="main-content">
            <div id="main-content-inner" style="width: 960px;">
                <div class="stepmenu">
                    <ul>
                        <li><a href="organization_information.aspx"><span>Step
                            <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" /></span> Organization
                            Information</a></li>
                        <li id="legal" runat="server"><a href="legal_information.aspx"><span>Step
                            <asp:Label ID="lbl_legal" runat="server" Text="2" CssClass="deactive" /></span>
                            Legal Information</a></li>
                        <li><a href="financial_information.aspx"><span>Step
                            <asp:Label ID="lbl_finance" runat="server" Text="3" CssClass="deactive" /></span>
                            Financial Information</a></li>
                        <li><a href="Original_Documents.aspx" class="current"><span class="active">Step
                            <asp:Label ID="lbl_original" runat="server" Text="4" CssClass="deactive" /></span>
                            Original Documents</a></li>
                    </ul>
                </div>
                <div class="clear">
                </div>
                <div class="content-grid">
                    <fieldset>
                        <legend>Documents To Upload </legend><strong style="text-align: center; color: Maroon;
                            padding-left: 490px;">
                            <asp:Label ID="lbl_massage" runat="server"></asp:Label></strong>
                        <br />
                        <br />
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td width="35%" colspan="2" align="left" valign="middle" class="notes">
                                    (Maximum upload size is 4 MB. .jpg, .jpeg, .pdf, .doc, .xlsx files allowed.)<br />
                                    indicates compulsary fields.
                                </td>
                            </tr>
                            <tr style="height: 10px;">
                                <td width="35%" colspan="2" align="left" valign="middle">
                                </td>
                            </tr>
                            <tr id="tr_tech_pro_services" runat="server" visible="false">
                                <td width="35%" align="right" valign="middle">
                                    Technical leaflets /details of products/services :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_tech_pro" runat="server" target="_blank">
                                        <asp:Image ID="Img_tech_pro" runat="server" Width="25px" Height="24px" />
                                    </a>
                                </td>
                            </tr>
                            <tr id="tr_par_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Partnership Deed its registration certificate incase of partnership firm :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_par_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_par_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_MSME_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    MSME Certificate :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_MSME_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_MSME_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_NSIC_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    NSIC Certificate :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_NSIC_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_NSIC_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                    <asp:Label ID="lbl_NSIC_cert" runat="server"></asp:Label>
                                    <asp:Label ID="lbl_NSIC_cert_valid_upto" runat="server" Text="(valid upto date)"
                                        ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_Incorporation" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Certificate of Incorporation in case of PVT/PUB Company :
                                </td>
                                <td width="51%" align="left" valign="middle">
                                    &nbsp; <a id="anc_Incorporation" runat="server" target="_blank">
                                        <asp:Image ID="img_Incorporation" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_mem_Association" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Memorandum of Association &amp; Articles of Association :<br />
                                    (In case of PVT/PUB Company)
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_mem_Association" runat="server" target="_blank">
                                        <asp:Image ID="img_mem_Association" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_Indian_Public_Sector" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Registration certificate from Indian Public Sector/Private Undertaking<br />
                                    (If applicable) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_Indian_Public_Sector" runat="server" target="_blank">
                                        <asp:Image ID="img_Indian_Public_Sector" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_doc_evid_pro" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Documentary evidence of proprietorship :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_doc_evid_pro" runat="server" target="_blank">
                                        <asp:Image ID="img_doc_evid_pro" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_Govt_per_ecport" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Your Govt Permission for Export of items to India :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_Govt_per_ecport" runat="server" target="_blank">
                                        <asp:Image ID="img_Govt_per_ecport" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_balsheet_pro_loss" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Audited Balance Sheet&amp; Profit &amp; Loss Account &amp; Annual Reports for the
                                    past 2 years :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_balsheet_pro_loss" runat="server" target="_blank">
                                        <asp:Image ID="img_balsheet_pro_loss" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_turnover_inUS" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Approx Annual Turnover in US $ during last 3 years (each to be shown separately)
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_turnover_inUS" runat="server" target="_blank">
                                        <asp:Image ID="img_turnover_inUS" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_five_order_cust" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    5 Major orders recently executed for your major customers :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_five_order_cust" runat="server" target="_blank">
                                        <asp:Image ID="img_five_order_cust" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_per_report" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Performance Reports/Work Done Certificates in respect of 3 Major orders recently
                                    executed for your major customers :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_per_report" runat="server" target="_blank">
                                        <asp:Image ID="img_per_report" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_list_plant_manu" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    List of Plant &amp; Machineries owned giving capacity /make &amp; year of manufacture<br />
                                    (in case of manufacture) :<br />
                                    <br />
                                    <strong>(Not applicable for ISO 9000 certified firms)<br />
                                    </strong>
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_list_plant_manu" runat="server" target="_blank">
                                        <asp:Image ID="img_list_plant_manu" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_doc15" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    <%-- <strong>(Not applicable for ISO 9000 certified firms)<br />
                                    </strong>--%>
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr id="tr_qc_instruments" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    List of Quality control &amp; Inspection Equipment other than standard measuring
                                    instruments :<br />
                                    <br />
                                    <strong>(Not applicable for ISO 9000 certified firms)</strong>
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_qc_instruments" runat="server" target="_blank">
                                        <asp:Image ID="img_qc_instruments" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_doc17" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    <%--  <strong>(Not applicable for ISO 9000 certified firms)</strong>--%>
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr id="tr_list_prod_services" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    List of details of your products/services (technical leaflets/literature/price list)
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_list_prod_services" runat="server" target="_blank">
                                        <asp:Image ID="img_list_prod_services" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_business_mdl" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Names &amp; designation of your officials who will directly transact business with
                                    MDL :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_business_mdl" runat="server" target="_blank">
                                        <asp:Image ID="img_business_mdl" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_Lloyds_dnv_bv" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Confirmation letter that firm/company accept third party inspection of your products
                                    by<br />
                                    Lloyds/DNV/BV ETC :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_Lloyds_dnv_bv" runat="server" target="_blank">
                                        <asp:Image ID="img_Lloyds_dnv_bv" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_auth_agencies" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Letter indicating the period of contract with your authorized after sales<br />
                                    service stations /agencies in India :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_auth_agencies" runat="server" target="_blank">
                                        <asp:Image ID="img_auth_agencies" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_interest_india" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Letter stating whether Directors/Partners/Proprietors have/has any other interest
                                    in India :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_interest_india" runat="server" target="_blank">
                                        <asp:Image ID="img_interest_india" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_manu_pro_nature" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Letter stating whether technology used For manufacturing is proprietary in nature
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_manu_pro_nature" runat="server" target="_blank">
                                        <asp:Image ID="img_manu_pro_nature" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_brief_inspection" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Brief write up on the inspection &amp; Quality control procedures followed :<span
                                        class="star">*</span><br />
                                    <br />
                                    <strong>(Not applicable for ISO 9000 certified firms)</strong>
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_brief_inspection" runat="server" target="_blank">
                                        <asp:Image ID="img_brief_inspection" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_doc25" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    <%-- <strong>(Not applicable for ISO 9000 certified firms)</strong>--%>
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr id="tr_dec_firm_company" runat="server">
                                <td align="right" valign="middle">
                                    Declaration by the firm/company that the information furnished is correct to<br />
                                    the best of their knowledge &amp; belief :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_dec_firm_company" runat="server" target="_blank">
                                        <asp:Image ID="img_dec_firm_company" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_cert_govt_psu" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Registration certificate of Govt. Undertaking/Defense PSU/DGQA :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_cert_govt_psu" runat="server" target="_blank">
                                        <asp:Image ID="img_cert_govt_psu" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_acc_cert_firm" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    ISO Certificate (Applicable for ISO accredited/certified firm/company) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_acc_cert_firm" runat="server" target="_blank">
                                        <asp:Image ID="img_acc_cert_firm" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                    <asp:Label ID="lbl_acc_cert_firm" runat="server"></asp:Label>
                                    <asp:Label ID="lbl_acc_cert_firm_valid_upto" runat="server" Text="(valid upto date)"
                                        ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_factory_licence" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Factory License (For manufacturer) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_factory_licence" runat="server" target="_blank">
                                        <asp:Image ID="img_factory_licence" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                    <asp:Label ID="lbl_factory_licence" runat="server"></asp:Label>
                                    <asp:Label ID="lbl_factory_licence_valid_upto_date" runat="server" Text="(valid upto date)"
                                        ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_shop_est_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Shops &amp; Establishment Certificate (Incase of Trader/ Stockiest/ Service Sub-contractor/
                                    Authorised agent) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_shop_est_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_shop_est_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                    <asp:Label ID="lbl_shop_est_cert" runat="server"></asp:Label>
                                    <asp:Label ID="lbl_shop_est_cert_valid_up_to" runat="server" Text="(valid upto date)"
                                        ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_labor_comm_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Labour commissioner Certificate ( In case of Labour Job) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_labor_comm_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_labor_comm_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_drug_license" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Drug License ( In case of Drug Manufacture) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_drug_license" runat="server" target="_blank">
                                        <asp:Image ID="img_drug_license" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_pwd_elec_con_lic" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    PWD Electrical Contractor License :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_pwd_elec_con_lic" runat="server" target="_blank">
                                        <asp:Image ID="img_pwd_elec_con_lic" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_boiler_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Registration certificate of Inspectorate of Boiler :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_boiler_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_boiler_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_Explosives_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Registration certificate of Inspectorate of Explosives :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_Explosives_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_Explosives_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_pan_copy" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    PAN copy :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_pan_copy" runat="server" target="_blank">
                                        <asp:Image ID="img_pan_copy" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_vat_reg_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    VAT Registration Certificate (For Manufacturer/Trader/Stockiest/Authorised agent):
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_vat_reg_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_vat_reg_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_cst_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    CST Certificate (For Manufacturer/Trader/Stockiest) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_cst_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_cst_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_excise_ert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Excise Registration certificate(For Manufacturer) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_excise_ert" runat="server" target="_blank">
                                        <asp:Image ID="img_excise_ert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_service_tax_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Service Tax Certificate (For services) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_service_tax_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_service_tax_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_Income_tax_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Income Tax Returns Acknowledgement for the past 3 years :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_Income_tax_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_Income_tax_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_Audit_profit_loss" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Audited Balance Sheet&amp; Profit &amp; Loss Account &amp;Annual Reports<br />
                                    For the past 3 years &amp; scheduled of Fixed Assets :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_Audit_profit_loss" runat="server" target="_blank">
                                        <asp:Image ID="img_Audit_profit_loss" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_turnover_threeyear" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Turn over during last 3 years :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_turnover_threeyear" runat="server" target="_blank">
                                        <asp:Image ID="img_turnover_threeyear" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_bank_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Valid Bank Solvency Certificate as per MDL format :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_bank_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_bank_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                    <asp:Label ID="lbl_bank_cert" runat="server"></asp:Label>
                                    <asp:Label ID="lbl_bank_cert_valid_up_to_date" runat="server" Text="(valid upto date)"
                                        ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_principal_letter" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Valid Authorization letter from Principal<br />
                                    (Applicable for Distributor/Dealers) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_principal_letter" runat="server" target="_blank">
                                        <asp:Image ID="img_principal_letter" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_major_order_govt" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    5 Major orders executed for GOVT/PSUs/Defence PSU during last 3 years :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_major_order_govt" runat="server" target="_blank">
                                        <asp:Image ID="img_major_order_govt" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_performance_cert" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Performance Reports/Work Done Certificates in respect of 5 Major<br />
                                    Orders executed for GOVT/ PSUs/ Defense PSU during last 3 years :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_performance_cert" runat="server" target="_blank">
                                        <asp:Image ID="img_performance_cert" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_list_plant_man" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    List of Plant &amp; Machineries owned (in case of manufacture) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_list_plant_man" runat="server" target="_blank">
                                        <asp:Image ID="img_list_plant_man" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_doc49" runat="server" visible="false">
                                <td colspan="2" align="left" valign="middle">
                                    <div class="notes">
                                        <strong>Not applicable :-</strong>
                                        <br />
                                        (a) for Central/State Govt.S tatutory Agencies (viz. BARC, Defense Organization)<br />
                                        (b) Public Sector Undertaking/Public Enterprises<br />
                                        (c) ISO 9001:2000 Series or any International Quality Management System Standards
                                        accredited companies with certification currently in force<br />
                                        (d) Large Public/Private Limited companies of repute listed on various stock exchanges<br />
                                        (e) Proprietary Items/Equipments Manufactures whose Products are incorporated in
                                        the design/Technical Specification for procurement<br />
                                        (f) Vendors listed in the DGQA compendium/sources nominated/specified by the customer
                                        viz. NAVY/Coastguard/ ONGC/Port Trusts Indigenization Authorities.<br />
                                        (g) On the basis of information received or obtained from MDL Overseas Liaison officers
                                        regarding those vendors that have been certified to ISO 9001:2000 Series Quality
                                        Management System Standards or its equivalent International Quality System Standard
                                        &amp; records of past purchases of Liaison office &amp; current performance of the
                                        vendors.</div>
                                </td>
                            </tr>
                            <tr valign="top" id="tr_rentrecipt_godown" runat="server" visible="false">
                                <td align="right">
                                    Latest Rent Receipts &amp; valuation of stock in case of GO Down/Warehouse<br />
                                    (applicable for Stockiest/service sub-contractor/Trader/Authorised agent)
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_rentrecipt_godown" runat="server" target="_blank">
                                        <asp:Image ID="img_rentrecipt_godown" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr valign="top" id="tr_qc_pro_adopted" runat="server">
                                <td align="right">
                                    Brief on Quality control procedures adopted :
                                    <br />
                                    (Not applicable for ISO 9000 firms)
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_qc_pro_adopted" runat="server" target="_blank">
                                        <asp:Image ID="img_qc_pro_adopted" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr valign="top" id="tr_dgqa_agencies" runat="server" visible="false">
                                <td align="right">
                                    Confirmation letter that firm/company is in a position to supply items duly approved
                                    by DGQA/Lloyds/ABS/IRS/DNVG/Other Third Party Agencies) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_dgqa_agencies" runat="server" target="_blank">
                                        <asp:Image ID="img_dgqa_agencies" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr valign="top" id="tr_mdl_purchase" runat="server" visible="false">
                                <td align="right">
                                    MDL Purchase Orders executed &amp; Tender Enquiries responded<br />
                                    for the past 3 years<br />
                                    (Applicable in case of renewal of registration) :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_mdl_purchase" runat="server" target="_blank">
                                        <asp:Image ID="img_mdl_purchase" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr1" runat="server" visible="false">
                                <td align="left" colspan="2" valign="middle" style="height: 10px;">
                                </td>
                            </tr>
                            <tr id="tr_copy" runat="server">
                                <td align="left" colspan="2" valign="middle">
                                </td>
                            </tr>
                            <tr id="tr_dtion_per_firm" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    <b>Vendor has to enclose scanned copies of following Declarations :</b><br />
                                    Declaration by the firm/company that the information pertaining to firm/company
                                    including all enclosures is correct &amp; true to the best of your knowledge&amp;
                                    belief as on date :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_dtion_per_firm" runat="server" target="_blank">
                                        <asp:Image ID="img_dtion_per_firm" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_blaklistby_govt" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Declaration by the firm/company that they are not banned/blacklisted by any Govt.
                                    Undertaking. If<br />
                                    banned/blacked by any Govt. Undertaking details to be furnished.
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_blaklistby_govt" runat="server" target="_blank">
                                        <asp:Image ID="img_blaklistby_govt" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_govt_dept_public" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Declaration by the firm/company that Proprietor/Partners/Directors individually
                                    or jointly are not associated with any firm /company with which the dealings have
                                    been banned by the state/central<br />
                                    Govt. Departments/ Public Sector Undertaking (Central/State)
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_govt_dept_public" runat="server" target="_blank">
                                        <asp:Image ID="img_govt_dept_public" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_mdl_personnel_servent" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Declaration / undertaking by the firm/company not to employ directly or indirectly
                                    MDL Personnel /Any Govt. Servants dismissed from service in Firms/companies business
                                    :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_mdl_personnel_servent" runat="server" target="_blank">
                                        <asp:Image ID="img_mdl_personnel_servent" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_contractor_mdl_work" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Declaration by the firm/company that registration, as MDL Contractor does not carry
                                    it, the right to business from MDL Works :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_contractor_mdl_work" runat="server" target="_blank">
                                        <asp:Image ID="img_contractor_mdl_work" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_contractor_mdl" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    Declaration by firm/company that they will not get themselves enlisted as contractor/s
                                    in the undertaking (MDL) under more than one Name :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_contractor_mdl" runat="server" target="_blank">
                                        <asp:Image ID="img_contractor_mdl" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                            <tr id="tr_relative_par_firm" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    If Directors or relatives have more than 50% stake in share holding of other companies
                                    or partnership firms or proprietary firms, list of such Directors and their relatives
                                    indicating names and addresses of such companies or partnership firms or proprietary
                                    firms to be attached :
                                </td>
                                <td align="left" valign="middle">
                                    &nbsp; <a id="anc_relative_par_firm" runat="server" target="_blank">
                                        <asp:Image ID="img_relative_par_firm" runat="server" Width="25px" Height="24px" />
                                    </a>&nbsp;
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="2" align="center" valign="middle">
                                <p align="center">
                                    <a href="financial_information.aspx" class="button width88">Previous</a></p>
                                <asp:HiddenField ID="hdd_today" runat="server" />
                                <asp:HiddenField ID="hdd_exp_date" runat="server" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>
    </form>
    <!--#include file="inc/footer.asp" -->
</body>
</html>
