<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Original_Documents.aspx.cs"
    ValidateRequest="false" Inherits="Original_Documents" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Original Documents :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>
    <script src="js/jquery.min.js" type="text/javascript"></script>
    <%------%>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function pageLoad() {
            var dob = document.getElementById("txtDate");
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                minDate: '0',
                yearRange: '1940:2050'
            });


            var dob = document.getElementById("txtDate");
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                minDate: '0',
                yearRange: '1940:2050'
            });
        }
    </script>
    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_shop_est_cert').blur(function () {
                var sel_date = $('#txt_shop_est_cert').val();
                var follow_up_date = $('#hdd_today').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('Shops & Establishment Certificate valid upto date must be greater than Today');
                                $('#txt_shop_est_cert').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_shop_est_cert').blur(function () {
                var sel_date = $('#hdd_exp_date').val();
                var follow_up_date = $('#txt_shop_est_cert').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('Shops & Establishment Certificate valid upto date must be less than expiry date');
                                $('#hdd_exp_date').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_bank_cert').blur(function () {
                var sel_date = $('#txt_bank_cert').val();
                var follow_up_date = $('#hdd_today').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('Valid Bank Solvency Certificate valid upto date must be greater than Today');
                                $('#txt_bank_cert').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_bank_cert').blur(function () {
                var sel_date = $('#hdd_exp_date').val();
                var follow_up_date = $('#txt_bank_cert').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('Valid Bank Solvency Certificate valid upto date must be less than expiry date');
                                $('#hdd_exp_date').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_factory_licence').blur(function () {
                var sel_date = $('#txt_factory_licence').val();
                var follow_up_date = $('#hdd_today').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('Factory License valid upto date must be greater than Today');
                                $('#txt_factory_licence').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_factory_licence').blur(function () {
                var sel_date = $('#hdd_exp_date').val();
                var follow_up_date = $('#txt_factory_licence').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('Factory License valid upto date must be less than expiry date');
                                $('#hdd_exp_date').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_acc_cert_firm').blur(function () {
                var sel_date = $('#txt_acc_cert_firm').val();
                var follow_up_date = $('#hdd_today').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('ISO Certificate valid upto date must be greater than Today');
                                $('#txt_acc_cert_firm').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_acc_cert_firm').blur(function () {
                var sel_date = $('#hdd_exp_date').val();
                var follow_up_date = $('#txt_acc_cert_firm').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('NSIC Certificate valid upto date must be less than expiry date');
                                $('#hdd_exp_date').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_NSIC_cert').blur(function () {
                var sel_date = $('#txt_NSIC_cert').val();
                var follow_up_date = $('#hdd_today').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('NSIC Certificate valid upto date must be greater than Today');
                                $('#txt_NSIC_cert').val('');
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_NSIC_cert').blur(function () {
                var sel_date = $('#hdd_exp_date').val();
                var follow_up_date = $('#txt_NSIC_cert').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Original_Documents.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('NSIC Certificate valid upto date must be less than expiry date');
                                $('#hdd_exp_date').val('');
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

    <!-- according menu -->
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
            <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="valid_box" runat="server" id="success" visible="false">
                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                    </div>
                    <div class="error_box" runat="server" id="error" visible="false">
                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                    </div>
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
                            <legend>Documents To Upload </legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="35%" colspan="2" align="left" valign="middle" class="notes">(Only PDF file with 500 KB each file size.)<br />
                                        <span class="star">*</span> indicates compulsary fields.
                                    </td>
                                </tr>
                                <tr style="height: 10px;">
                                    <td width="35%" colspan="2" align="left" valign="middle"></td>
                                </tr>
                                <tr id="tr_tech_pro_services" runat="server" visible="false">
                                    <td width="35%" align="right" valign="middle">Technical leaflets /details of products/services<span class="star">*</span>
                                    </td>
                                    <td width="65%" align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_tech_pro_services" runat="server" />&nbsp;
                                    <asp:Button ID="btn_tech_pro" runat="server" Height="26" Class="button" ValidationGroup="tech_pro_services"
                                        Text="Upload" OnClick="btn_tech_pro_Click" />
                                        <a id="anc_tech_pro" runat="server" target="_blank">
                                            <asp:Image ID="Img_tech_pro" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_tech_pro" runat="server" Visible="false" OnClick="lbtn_tech_pro_Click">
                                            <asp:Image ID="Image1" runat="server" Width="15px" Height="15px" ImageUrl="~/images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="tech_pro_services"
                                        ControlToValidate="Fup_tech_pro_services" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_par_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">Partnership Deed its registration certificate incase of partnership firm<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_par_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_par_cert" runat="server" Height="26" Class="button" ValidationGroup="par_cert"
                                        Text="Upload" OnClick="btn_par_cert_Click" />
                                        <a id="anc_par_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_par_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_par_cert" runat="server" Visible="false" OnClick="lbtn_par_cert_Click">
                                            <asp:Image ID="Image3" runat="server" Width="15px" Height="15px" ImageUrl="~/images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredpar_cert" runat="server" ValidationGroup="par_cert"
                                        ControlToValidate="Fup_par_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_MSME_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">MSME Certificate
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_MSME_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_MSME_cert" runat="server" Height="26" Class="button" ValidationGroup="MSME_cert"
                                        Text="Upload" OnClick="btn_MSME_cert_Click" />
                                        <a id="anc_MSME_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_MSME_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_MSME_cert" runat="server" Visible="false" OnClick="lbtn_MSME_cert_Click">
                                            <asp:Image ID="Image4" runat="server" Width="15px" Height="15px" ImageUrl="~/images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <%-- <asp:RequiredFieldValidator ID="RequiredMSME_cert" runat="server" ValidationGroup="MSME_cert"
                                        ControlToValidate="Fup_MSME_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="left" valign="middle" id="tr_NSIC_cert" runat="server" visible="false"
                                        style="padding: 0px;">
                                        <table width="100%" height="0%" border="0" cellpadding="5" cellspacing="0">
                                            <tr>
                                                <td width="35%" height="52%" align="right">NSIC Certificate Expire Date <span class="star">*</span>
                                                </td>
                                                <td width="65%">
                                                    <asp:TextBox ID="txt_NSIC_cert" runat="server"></asp:TextBox>
                                                    <cc1:CalendarExtender ID="cal_NSIC_Certificate" runat="server" TargetControlID="txt_NSIC_cert"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>
                                                    <cc1:MaskedEditExtender ID="MaskedEditExtender4" runat="server" Mask="99/99/9999"
                                                        MaskType="Date" TargetControlID="txt_NSIC_cert">
                                                    </cc1:MaskedEditExtender>
                                                    <span class="star">(* Date valid up to) </span>

                                                    <asp:TextBox ID="txtDate" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="48%" width="35%" align="right">NSIC Certificate
                                                </td>
                                                <td>
                                                    <asp:FileUpload ID="Fup_NSIC_cert" runat="server" />
                                                    &nbsp;
                                                <asp:Button ID="btn_NSIC_cert" runat="server" Height="26" Class="button" Text="Upload"
                                                    OnClick="btn_NSIC_cert_Click" />
                                                    <a id="anc_NSIC_cert" runat="server" target="_blank">
                                                        <asp:Image ID="img_NSIC_cert" runat="server" Width="25px" Height="24px" /></a>
                                                    <asp:LinkButton ID="lbtn_NSIC_cert" runat="server" Visible="false" OnClick="lbtn_NSIC_cert_Click">
                                                        <asp:Image ID="Image5" runat="server" Width="15px" Height="15px" ImageUrl="~/images/icon_delete.jpg" />
                                                    </asp:LinkButton>
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="tr_Incorporation" runat="server" visible="false">
                                    <td align="right" valign="middle">Certificate of Incorporation in case of PVT/PUB Company<span class="star">*</span>
                                    </td>
                                    <td width="51%" align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_Incorporation" runat="server" />&nbsp;
                                    <asp:Button ID="btn_Incorporation" runat="server" Height="26" Class="button" ValidationGroup="Incorporation"
                                        Text="Upload" OnClick="btn_Incorporation_Click" />
                                        <a id="anc_Incorporation" runat="server" target="_blank">
                                            <asp:Image ID="img_Incorporation" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_Incorporation" runat="server" Visible="false" OnClick="lbtn_Incorporation_Click">
                                            <asp:Image ID="Image20" runat="server" Width="15px" Height="15px" ImageUrl="~/images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredIncorporation" runat="server" ValidationGroup="Incorporation"
                                        ControlToValidate="Fup_Incorporation" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_mem_Association" runat="server" visible="false">
                                    <td align="right" valign="middle">Memorandum of Association &amp; Articles of Association<span class="star">*</span><br />
                                        (In case of PVT/PUB Company)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_mem_Association" runat="server" />&nbsp;
                                    <asp:Button ID="btn_mem_Association" runat="server" Height="26" Class="button" ValidationGroup="mem_Association"
                                        Text="Upload" OnClick="btn_mem_Association_Click" />
                                        <a id="anc_mem_Association" runat="server" target="_blank">
                                            <asp:Image ID="img_mem_Association" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_mem_Association" runat="server" Visible="false" OnClick="lbtn_mem_Association_Click">
                                            <asp:Image ID="Image19" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredmem_Association" runat="server" ValidationGroup="mem_Association"
                                        ControlToValidate="Fup_mem_Association" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_Indian_Public_Sector" runat="server" visible="false">
                                    <td align="right" valign="middle">Registration certificate from Indian Public Sector/Private Undertaking<br />
                                        (If applicable)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_Indian_Public_Sector" runat="server" />&nbsp;
                                    <asp:Button ID="btn_Indian_Public_Sector" runat="server" Height="26" Class="button"
                                        ValidationGroup="Indian_Public_Sector" Text="Upload" OnClick="btn_Indian_Public_Sector_Click" />
                                        <a id="anc_Indian_Public_Sector" runat="server" target="_blank">
                                            <asp:Image ID="img_Indian_Public_Sector" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_Indian_Public_Sector" runat="server" Visible="false" OnClick="lbtn_Indian_Public_Sector_Click">
                                            <asp:Image ID="Image18" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_doc_evid_pro" runat="server" visible="false">
                                    <td align="right" valign="middle">Documentary evidence of proprietorship<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_doc_evid_pro" runat="server" />&nbsp;
                                    <asp:Button ID="btn_doc_evid_pro" runat="server" Height="26" Class="button" ValidationGroup="doc_evid_pro"
                                        Text="Upload" OnClick="btn_doc_evid_pro_Click" />
                                        <a id="anc_doc_evid_pro" runat="server" target="_blank">
                                            <asp:Image ID="img_doc_evid_pro" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_doc_evid_pro" runat="server" Visible="false" OnClick="lbtn_doc_evid_pro_Click">
                                            <asp:Image ID="Image21" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requireddoc_evid_pro" runat="server" ValidationGroup="doc_evid_pro"
                                        ControlToValidate="Fup_doc_evid_pro" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_Govt_per_ecport" runat="server" visible="false">
                                    <td align="right" valign="middle">Your Govt Permission for Export of items to India<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_Govt_per_ecport" runat="server" />&nbsp;
                                    <asp:Button ID="btn_Govt_per_ecport" runat="server" Height="26" Class="button" ValidationGroup="Govt_per_ecport"
                                        Text="Upload" OnClick="btn_Govt_per_ecport_Click" />
                                        <a id="anc_Govt_per_ecport" runat="server" target="_blank">
                                            <asp:Image ID="img_Govt_per_ecport" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_Govt_per_ecport" runat="server" Visible="false" OnClick="lbtn_Govt_per_ecport_Click">
                                            <asp:Image ID="Image22" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredGovt_per_ecport" runat="server" ValidationGroup="Govt_per_ecport"
                                        ControlToValidate="Fup_Govt_per_ecport" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_balsheet_pro_loss" runat="server" visible="false">
                                    <td align="right" valign="middle">Audited Balance Sheet&amp; Profit &amp; Loss Account &amp; Annual Reports for the
                                    past 2 years<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_balsheet_pro_loss" runat="server" />&nbsp;
                                    <asp:Button ID="btn_balsheet_pro_loss" runat="server" Height="26" Class="button"
                                        ValidationGroup="balsheet_pro_loss" Text="Upload" OnClick="btn_balsheet_pro_loss_Click" />
                                        <a id="anc_balsheet_pro_loss" runat="server" target="_blank">
                                            <asp:Image ID="img_balsheet_pro_loss" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_balsheet_pro_loss" runat="server" Visible="false" OnClick="lbtn_balsheet_pro_loss_Click">
                                            <asp:Image ID="Image23" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredbalsheet_pro_loss" runat="server" ValidationGroup="balsheet_pro_loss"
                                        ControlToValidate="Fup_balsheet_pro_loss" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_turnover_inUS" runat="server" visible="false">
                                    <td align="right" valign="middle">Approx Annual Turnover in US $ during last 3 years (each to be shown separately)<span
                                        class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_turnover_inUS" runat="server" />&nbsp;
                                    <asp:Button ID="btn_turnover_inUS" runat="server" Height="26" Class="button" ValidationGroup="turnover_inUS"
                                        Text="Upload" OnClick="btn_turnover_inUS_Click" />
                                        <a id="anc_turnover_inUS" runat="server" target="_blank">
                                            <asp:Image ID="img_turnover_inUS" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_turnover_inUS" runat="server" Visible="false" OnClick="lbtn_turnover_inUS_Click">
                                            <asp:Image ID="Image24" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredturnover_inUS" runat="server" ValidationGroup="turnover_inUS"
                                        ControlToValidate="Fup_turnover_inUS" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_five_order_cust" runat="server" visible="false">
                                    <td align="right" valign="middle">5 Major orders recently executed for your major customers<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_five_order_cust" runat="server" />&nbsp;
                                    <asp:Button ID="btn_five_order_cust" runat="server" Height="26" Class="button" ValidationGroup="five_order_cust"
                                        Text="Upload" OnClick="btn_five_order_cust_Click" />
                                        <a id="anc_five_order_cust" runat="server" target="_blank">
                                            <asp:Image ID="img_five_order_cust" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_five_order_cust" runat="server" Visible="false" OnClick="lbtn_five_order_cust_Click">
                                            <asp:Image ID="Image25" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredfive_order_cust" runat="server" ValidationGroup="five_order_cust"
                                        ControlToValidate="Fup_five_order_cust" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_per_report" runat="server" visible="false">
                                    <td align="right" valign="middle">Performance Reports/Work Done Certificates in respect of 3 Major orders recently
                                    executed for your major customers<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_per_report" runat="server" />&nbsp;
                                    <asp:Button ID="btn_per_report" runat="server" Height="26" Class="button" ValidationGroup="per_report"
                                        Text="Upload" OnClick="btn_per_report_Click" />
                                        <a id="anc_per_report" runat="server" target="_blank">
                                            <asp:Image ID="img_per_report" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_per_report" runat="server" Visible="false" OnClick="lbtn_per_report_Click">
                                            <asp:Image ID="Image26" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredper_report" runat="server" ValidationGroup="per_report"
                                        ControlToValidate="Fup_per_report" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_list_plant_manu" runat="server" visible="false">
                                    <td align="right" valign="middle">List of Plant &amp; Machineries owned giving capacity /make &amp; year of manufacture<br />
                                        (in case of manufacture)
                                    <br />
                                        <strong>(Not applicable for ISO 9000 certified firms)<br />
                                        </strong>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_list_plant_manu" runat="server" />&nbsp;
                                    <asp:Button ID="btn_list_plant_manu" runat="server" Height="26" Class="button" ValidationGroup="list_plant_manu"
                                        Text="Upload" OnClick="btn_list_plant_manu_Click" />
                                        <a id="anc_list_plant_manu" runat="server" target="_blank">
                                            <asp:Image ID="img_list_plant_manu" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_list_plant_manu" runat="server" Visible="false" OnClick="lbtn_list_plant_manu_Click">
                                            <asp:Image ID="Image27" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_doc15" runat="server" visible="false">
                                    <td align="right" valign="middle">
                                        <%-- <strong>(Not applicable for ISO 9000 certified firms)<br />
                                    </strong>--%>
                                    </td>
                                    <td align="left" valign="middle">&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_qc_instruments" runat="server" visible="false">
                                    <td align="right" valign="middle">List of Quality control &amp; Inspection Equipment other than standard measuring
                                    instruments<br />
                                        <br />
                                        <strong>(Not applicable for ISO 9000 certified firms)</strong>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_qc_instruments" runat="server" />&nbsp;
                                    <asp:Button ID="btn_qc_instruments" runat="server" Height="26" Class="button" ValidationGroup="qc_instruments"
                                        Text="Upload" OnClick="btn_qc_instruments_Click" />
                                        <a id="anc_qc_instruments" runat="server" target="_blank">
                                            <asp:Image ID="img_qc_instruments" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_qc_instruments" runat="server" Visible="false" OnClick="lbtn_qc_instruments_Click">
                                            <asp:Image ID="Image28" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_doc17" runat="server" visible="false">
                                    <td align="right" valign="middle">
                                        <%--  <strong>(Not applicable for ISO 9000 certified firms)</strong>--%>
                                    </td>
                                    <td align="left" valign="middle">&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_list_prod_services" runat="server" visible="false">
                                    <td align="right" valign="middle">List of details of your products/services (technical leaflets/literature/price list)<span
                                        class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_list_prod_services" runat="server" />&nbsp;
                                    <asp:Button ID="btn_list_prod_services" runat="server" Height="26" Class="button"
                                        ValidationGroup="list_prod_services" Text="Upload" OnClick="btn_list_prod_services_Click" />
                                        <a id="anc_list_prod_services" runat="server" target="_blank">
                                            <asp:Image ID="img_list_prod_services" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_list_prod_services" runat="server" Visible="false" OnClick="lbtn_list_prod_services_Click">
                                            <asp:Image ID="Image29" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredlist_prod_services" runat="server" ValidationGroup="list_prod_services"
                                        ControlToValidate="Fup_list_prod_services" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_business_mdl" runat="server" visible="false">
                                    <td align="right" valign="middle">Names &amp; designation of your officials who will directly transact business with
                                    MDL<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_business_mdl" runat="server" />&nbsp;
                                    <asp:Button ID="btn_business_mdl" runat="server" Height="26" Class="button" ValidationGroup="business_mdl"
                                        Text="Upload" OnClick="btn_business_mdl_Click" />
                                        <a id="anc_business_mdl" runat="server" target="_blank">
                                            <asp:Image ID="img_business_mdl" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_business_mdl" runat="server" Visible="false" OnClick="lbtn_business_mdl_Click">
                                            <asp:Image ID="Image30" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredbusiness_mdl" runat="server" ValidationGroup="business_mdl"
                                        ControlToValidate="Fup_business_mdl" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_Lloyds_dnv_bv" runat="server" visible="false">
                                    <td align="right" valign="middle">Confirmation letter that firm/company accept third party inspection of your products
                                    by<br />
                                        Lloyds/DNV/BV ETC<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_Lloyds_dnv_bv" runat="server" />&nbsp;
                                    <asp:Button ID="btn_Lloyds_dnv_bv" runat="server" Height="26" Class="button" ValidationGroup="Lloyds_dnv_bv"
                                        Text="Upload" OnClick="btn_Lloyds_dnv_bv_Click" />
                                        <a id="anc_Lloyds_dnv_bv" runat="server" target="_blank">
                                            <asp:Image ID="img_Lloyds_dnv_bv" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_Lloyds_dnv_bv" runat="server" Visible="false" OnClick="lbtn_Lloyds_dnv_bv_Click">
                                            <asp:Image ID="Image31" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredLloyds_dnv_bv" runat="server" ValidationGroup="Lloyds_dnv_bv"
                                        ControlToValidate="Fup_Lloyds_dnv_bv" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_auth_agencies" runat="server" visible="false">
                                    <td align="right" valign="middle">Letter indicating the period of contract with your authorized after sales<br />
                                        service stations /agencies in India
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_auth_agencies" runat="server" />&nbsp;
                                    <asp:Button ID="btn_auth_agencies" runat="server" Height="26" Class="button" ValidationGroup="auth_agencies"
                                        Text="Upload" OnClick="btn_auth_agencies_Click" />
                                        <a id="anc_auth_agencies" runat="server" target="_blank">
                                            <asp:Image ID="img_auth_agencies" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_auth_agencies" runat="server" Visible="false" OnClick="lbtn_auth_agencies_Click">
                                            <asp:Image ID="Image32" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_interest_india" runat="server" visible="false">
                                    <td align="right" valign="middle">Letter stating whether Directors/Partners/Proprietors have/has any other interest
                                    in India<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_interest_india" runat="server" />&nbsp;
                                    <asp:Button ID="btn_interest_india" runat="server" Height="26" Class="button" ValidationGroup="interest_india"
                                        Text="Upload" OnClick="btn_interest_india_Click" />
                                        <a id="anc_interest_india" runat="server" target="_blank">
                                            <asp:Image ID="img_interest_india" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_interest_india" runat="server" Visible="false" OnClick="lbtn_interest_india_Click">
                                            <asp:Image ID="Image33" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredinterest_india" runat="server" ValidationGroup="interest_india"
                                        ControlToValidate="Fup_interest_india" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_manu_pro_nature" runat="server" visible="false">
                                    <td align="right" valign="middle">Letter stating whether technology used For manufacturing is proprietary in nature<span
                                        class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_manu_pro_nature" runat="server" />&nbsp;
                                    <asp:Button ID="btn_manu_pro_nature" runat="server" Height="26" Class="button" ValidationGroup="manu_pro_nature"
                                        Text="Upload" OnClick="btn_manu_pro_nature_Click" />
                                        <a id="anc_manu_pro_nature" runat="server" target="_blank">
                                            <asp:Image ID="img_manu_pro_nature" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_manu_pro_nature" runat="server" Visible="false" OnClick="lbtn_manu_pro_nature_Click">
                                            <asp:Image ID="Image34" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredmanu_pro_nature" runat="server" ValidationGroup="manu_pro_nature"
                                        ControlToValidate="Fup_manu_pro_nature" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_brief_inspection" runat="server" visible="false">
                                    <td align="right" valign="middle">Brief write up on the inspection &amp; Quality control procedures followed<br />
                                        <br />
                                        <strong>(Not applicable for ISO 9000 certified firms)</strong>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_brief_inspection" runat="server" />&nbsp;
                                    <asp:Button ID="btn_brief_inspection" runat="server" Height="26" Class="button" ValidationGroup="brief_inspection"
                                        Text="Upload" OnClick="btn_brief_inspection_Click" />
                                        <a id="anc_brief_inspection" runat="server" target="_blank">
                                            <asp:Image ID="img_brief_inspection" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_brief_inspection" runat="server" Visible="false" OnClick="lbtn_brief_inspection_Click">
                                            <asp:Image ID="Image35" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_doc25" runat="server" visible="false">
                                    <td align="right" valign="middle">
                                        <%-- <strong>(Not applicable for ISO 9000 certified firms)</strong>--%>
                                    </td>
                                    <td align="left" valign="middle">&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_dec_firm_company" runat="server">
                                    <td align="right" valign="middle">Declaration by the firm/company that the information furnished is correct to<br />
                                        the best of their knowledge &amp; belief<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_dec_firm_company" runat="server" />&nbsp;
                                    <asp:Button ID="btn_dec_firm_company" runat="server" Height="26" Class="button" ValidationGroup="dec_firm_company"
                                        Text="Upload" OnClick="btn_dec_firm_company_Click" />
                                        <a id="anc_dec_firm_company" runat="server" target="_blank">
                                            <asp:Image ID="img_dec_firm_company" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_dec_firm_company" runat="server" Visible="false" OnClick="lbtn_dec_firm_company_Click">
                                            <asp:Image ID="Image36" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requireddec_firm_company" runat="server" ValidationGroup="dec_firm_company"
                                        ControlToValidate="Fup_dec_firm_company" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_cert_govt_psu" runat="server" visible="false">
                                    <td align="right" valign="middle">Registration certificate of Govt. Undertaking/Defense PSU/DGQA<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_cert_govt_psu" runat="server" />&nbsp;
                                    <asp:Button ID="btn_cert_govt_psu" runat="server" Height="26" Class="button" ValidationGroup="cert_govt_psu"
                                        Text="Upload" OnClick="btn_cert_govt_psu_Click" />
                                        <a id="anc_cert_govt_psu" runat="server" target="_blank">
                                            <asp:Image ID="img_cert_govt_psu" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_cert_govt_psu" runat="server" Visible="false" OnClick="lbtn_cert_govt_psu_Click">
                                            <asp:Image ID="Image37" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredcert_govt_psu" runat="server" ValidationGroup="cert_govt_psu"
                                        ControlToValidate="Fup_cert_govt_psu" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="middle" colspan="2" id="tr_acc_cert_firm" runat="server"
                                        visible="false" style="padding: 0px;">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                            <tr>
                                                <td width="35%" align="right" valign="top">ISO Certificate Expire Date <span class="star">*</span>
                                                </td>
                                                <td width="65%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_acc_cert_firm" runat="server"></asp:TextBox>
                                                    <span class="star">(* Date valid up to) </span>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="acc_cert_firm"
                                                        ControlToValidate="txt_acc_cert_firm" ErrorMessage="Please Enter ISO Certificate Valid Date"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" valign="middle">ISO Certificate (Applicable for ISO accredited/certified firm/company)<span class="star">*</span>
                                                    <cc1:CalendarExtender ID="Calendartxt_acc_cert_firm" runat="server" TargetControlID="txt_acc_cert_firm"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>
                                                    <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Mask="99/99/9999"
                                                        MaskType="Date" TargetControlID="txt_acc_cert_firm">
                                                    </cc1:MaskedEditExtender>
                                                </td>
                                                <td align="left" valign="middle">
                                                    <asp:FileUpload ID="Fup_acc_cert_firm" runat="server" />&nbsp;
                                                <asp:Button ID="btn_acc_cert_firm" runat="server" Height="26" Class="button" ValidationGroup="acc_cert_firm"
                                                    Text="Upload" OnClick="btn_acc_cert_firm_Click" />
                                                    <a id="anc_acc_cert_firm" runat="server" target="_blank">
                                                        <asp:Image ID="img_acc_cert_firm" runat="server" Width="25px" Height="24px" />
                                                    </a>
                                                    <asp:LinkButton ID="lbtn_acc_cert_firm" runat="server" Visible="false" OnClick="lbtn_acc_cert_firm_Click">
                                                        <asp:Image ID="Image38" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                                    </asp:LinkButton>
                                                    <asp:RequiredFieldValidator ID="Requiredacc_cert_firm" runat="server" ValidationGroup="acc_cert_firm"
                                                        ControlToValidate="Fup_acc_cert_firm" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="middle" colspan="2" id="tr_factory_licence" runat="server"
                                        visible="false" style="padding: 0px;">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                            <tr>
                                                <td width="35%" align="right" valign="top">Factory License Expire Date<span class="star">*</span>
                                                </td>
                                                <td width="65%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_factory_licence" runat="server"></asp:TextBox>
                                                    <span class="star">(* Date valid up to) </span>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="factory_licence"
                                                        ControlToValidate="txt_factory_licence" ErrorMessage="Please Enter Factory License Valid Date"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" valign="middle">
                                                    <div style="width: auto; float: right;">
                                                        <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txt_factory_licence"
                                                            PopupButtonID="ImageButton3" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="99/99/9999"
                                                            MaskType="Date" TargetControlID="txt_factory_licence">
                                                        </cc1:MaskedEditExtender>
                                                        Factory License (For manufacturer)<span class="star">*</span>
                                                    </div>
                                                </td>
                                                <td align="left" valign="middle">
                                                    <asp:FileUpload ID="Fup_factory_licence" runat="server" />
                                                    <asp:Button ID="btn_factory_licence" runat="server" Height="26" Class="button" ValidationGroup="factory_licence"
                                                        Text="Upload" OnClick="btn_factory_licence_Click" />
                                                    <a id="anc_factory_licence" runat="server" target="_blank">
                                                        <asp:Image ID="img_factory_licence" runat="server" Width="25px" Height="24px" />
                                                    </a>
                                                    <asp:LinkButton ID="lbtn_factory_licence" runat="server" Visible="false" OnClick="lbtn_factory_licence_Click">
                                                        <asp:Image ID="Image39" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                                    </asp:LinkButton>
                                                    <asp:RequiredFieldValidator ID="Requiredfactory_licence" runat="server" ValidationGroup="factory_licence"
                                                        ControlToValidate="Fup_factory_licence" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="middle" id="tr_shop_est_cert" runat="server" visible="false"
                                        colspan="2" style="padding: 0px;">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                            <tr>
                                                <td width="35%" align="right" valign="middle">Shops &amp; Establishment Certificate Expire Date<span class="star">*</span>
                                                </td>
                                                <td width="65%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_shop_est_cert" runat="server"></asp:TextBox>
                                                    <span class="star">(* Date valid up to)</span>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="shop_est_cert"
                                                        ControlToValidate="txt_shop_est_cert" ErrorMessage="Please Enter  Shops Establishment Certificate Valid Date"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" valign="middle">
                                                    <cc1:CalendarExtender ID="Calendartxt_shop_est_cert" runat="server" TargetControlID="txt_shop_est_cert"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>
                                                    <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99/99/9999"
                                                        MaskType="Date" TargetControlID="txt_shop_est_cert">
                                                    </cc1:MaskedEditExtender>
                                                    Shops &amp; Establishment Certificate (Incase of Trader/ Stockiest/ Service Sub-contractor/
                                                Authorised agent)<span class="star">*</span>
                                                </td>
                                                <td align="left" valign="middle">
                                                    <asp:FileUpload ID="Fup_shop_est_cert" runat="server" />
                                                    &nbsp;
                                                <asp:Button ID="btn_shop_est_cert" runat="server" Height="26" Class="button" ValidationGroup="shop_est_cert"
                                                    Text="Upload" OnClick="btn_shop_est_cert_Click" />
                                                    <a id="anc_shop_est_cert" runat="server" target="_blank">
                                                        <asp:Image ID="img_shop_est_cert" runat="server" Width="25px" Height="24px" /></a>
                                                    <asp:LinkButton ID="lbtn_shop_est_cert" runat="server" Visible="false" OnClick="lbtn_shop_est_cert_Click">
                                                        <asp:Image ID="Image40" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                                    </asp:LinkButton>
                                                    <asp:RequiredFieldValidator ID="Requiredshop_est_cert" runat="server" ValidationGroup="shop_est_cert"
                                                        ControlToValidate="Fup_shop_est_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="tr_labor_comm_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">Labour commissioner Certificate ( In case of Labour Job)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_labor_comm_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_labor_comm_cert" runat="server" Height="26" Class="button" ValidationGroup="labor_comm_cert"
                                        Text="Upload" OnClick="btn_labor_comm_cert_Click" />
                                        <a id="anc_labor_comm_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_labor_comm_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_labor_comm_cert" runat="server" Visible="false" OnClick="lbtn_labor_comm_cert_Click">
                                            <asp:Image ID="Image17" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_drug_license" runat="server" visible="false">
                                    <td align="right" valign="middle">Drug License ( In case of Drug Manufacture)<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_drug_license" runat="server" />&nbsp;
                                    <asp:Button ID="btn_drug_license" runat="server" Height="26" Class="button" ValidationGroup="drug_license"
                                        Text="Upload" OnClick="btn_drug_license_Click" />
                                        <a id="anc_drug_license" runat="server" target="_blank">
                                            <asp:Image ID="img_drug_license" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_drug_license" runat="server" Visible="false" OnClick="lbtn_drug_license_Click">
                                            <asp:Image ID="Image41" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requireddrug_license" runat="server" ValidationGroup="drug_license"
                                        ControlToValidate="Fup_drug_license" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_pwd_elec_con_lic" runat="server" visible="false">
                                    <td align="right" valign="middle">PWD Electrical Contractor License
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_pwd_elec_con_lic" runat="server" />&nbsp;
                                    <asp:Button ID="btn_pwd_elec_con_lic" runat="server" Height="26" Class="button" Text="Upload"
                                        OnClick="btn_pwd_elec_con_lic_Click" />
                                        <a id="anc_pwd_elec_con_lic" runat="server" target="_blank">
                                            <asp:Image ID="img_pwd_elec_con_lic" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_pwd_elec_con_lic" runat="server" Visible="false" OnClick="lbtn_pwd_elec_con_lic_Click">
                                            <asp:Image ID="Image16" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_boiler_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">Registration certificate of Inspectorate of Boiler
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_boiler_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_boiler_cert" runat="server" Height="26" Class="button" Text="Upload"
                                        OnClick="btn_boiler_cert_Click" />
                                        <a id="anc_boiler_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_boiler_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_boiler_cert" runat="server" Visible="false" OnClick="lbtn_boiler_cert_Click">
                                            <asp:Image ID="Image15" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_Explosives_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">Registration certificate of Inspectorate of Explosives
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_Explosives_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_Explosives_cert" runat="server" Height="26" Class="button" Text="Upload"
                                        OnClick="btn_Explosives_cert_Click" />
                                        <a id="anc_Explosives_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_Explosives_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_Explosives_cert" runat="server" Visible="false" OnClick="lbtn_Explosives_cert_Click">
                                            <asp:Image ID="Image14" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_pan_copy" runat="server" visible="false">
                                    <td align="right" valign="middle">PAN copy<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_pan_copy" runat="server" />&nbsp;
                                    <asp:Button ID="btn_pan_copy" runat="server" Height="26" Class="button" ValidationGroup="pan_copy"
                                        Text="Upload" OnClick="btn_pan_copy_Click" />
                                        <a id="anc_pan_copy" runat="server" target="_blank">
                                            <asp:Image ID="img_pan_copy" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_pan_copy" runat="server" Visible="false" OnClick="lbtn_pan_copy_Click">
                                            <asp:Image ID="Image42" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredpan_copy" runat="server" ValidationGroup="pan_copy"
                                        ControlToValidate="Fup_pan_copy" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_vat_reg_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">VAT Registration Certificate (For Manufacturer/Trader/Stockiest/Authorised agent)<span
                                        class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_vat_reg_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_vat_reg_cert" runat="server" Height="26" Class="button" Text="Upload"
                                        ValidationGroup="vat_reg_cert" OnClick="btn_vat_reg_cert_Click" />
                                        <a id="anc_vat_reg_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_vat_reg_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_vat_reg_cert" runat="server" Visible="false" OnClick="lbtn_vat_reg_cert_Click">
                                            <asp:Image ID="Image43" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredvat_reg_cert" runat="server" ValidationGroup="vat_reg_cert"
                                        ControlToValidate="Fup_vat_reg_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_cst_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">CST Certificate (For Manufacturer/Trader/Stockiest)<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_cst_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_cst_cert" runat="server" Height="26" Class="button" Text="Upload"
                                        ValidationGroup="cst_cert" OnClick="btn_cst_cert_Click" />
                                        <a id="anc_cst_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_cst_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_cst_cert" runat="server" Visible="false" OnClick="lbtn_cst_cert_Click">
                                            <asp:Image ID="Image44" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredcst_cert" runat="server" ValidationGroup="cst_cert"
                                        ControlToValidate="Fup_cst_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_excise_ert" runat="server" visible="false">
                                    <td align="right" valign="middle">Excise Registration certificate(For Manufacturer)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_excise_ert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_excise_ert" runat="server" Height="26" Class="button" Text="Upload"
                                        OnClick="btn_excise_ert_Click" />
                                        <a id="anc_excise_ert" runat="server" target="_blank">
                                            <asp:Image ID="img_excise_ert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_excise_ert" runat="server" Visible="false" OnClick="lbtn_excise_ert_Click">
                                            <asp:Image ID="Image13" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_service_tax_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">Service Tax Certificate (For services)<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_service_tax_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_service_tax_cert" runat="server" Height="26" Class="button" ValidationGroup="service_tax_cert"
                                        Text="Upload" OnClick="btn_service_tax_cert_Click" />
                                        <a id="anc_service_tax_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_service_tax_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_service_tax_cert" runat="server" Visible="false" OnClick="lbtn_service_tax_cert_Click">
                                            <asp:Image ID="Image45" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredservice_tax_cert" runat="server" ValidationGroup="service_tax_cert"
                                        ControlToValidate="Fup_service_tax_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_Income_tax_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">Income Tax Returns Acknowledgement for the past 3 years<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_Income_tax_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_Income_tax_cert" runat="server" Height="26" ValidationGroup="Income_tax_cert"
                                        Class="button" Text="Upload" OnClick="btn_Income_tax_cert_Click" />
                                        <a id="anc_Income_tax_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_Income_tax_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_Income_tax_cert" runat="server" Visible="false" OnClick="lbtn_Income_tax_cert_Click">
                                            <asp:Image ID="Image46" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredIncome_tax_cert" runat="server" ValidationGroup="Income_tax_cert"
                                        ControlToValidate="Fup_Income_tax_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_Audit_profit_loss" runat="server" visible="false">
                                    <td align="right" valign="middle">Audited Balance Sheet&amp; Profit &amp; Loss Account &amp;Annual Reports<br />
                                        For the past 3 years &amp; scheduled of Fixed Assets<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_Audit_profit_loss" runat="server" />&nbsp;
                                    <asp:Button ID="btn_Audit_profit_loss" runat="server" Height="26" Class="button"
                                        ValidationGroup="Audit_profit_loss" Text="Upload" OnClick="btn_Audit_profit_loss_Click" />
                                        <a id="anc_Audit_profit_loss" runat="server" target="_blank">
                                            <asp:Image ID="img_Audit_profit_loss" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_Audit_profit_loss" runat="server" Visible="false" OnClick="lbtn_Audit_profit_loss_Click">
                                            <asp:Image ID="Image47" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="RequiredAudit_profit_loss" runat="server" ValidationGroup="Audit_profit_loss"
                                        ControlToValidate="Fup_Audit_profit_loss" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_turnover_threeyear" runat="server" visible="false">
                                    <td align="right" valign="middle">Turn over during last 3 years<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_turnover_threeyear" runat="server" />&nbsp;
                                    <asp:Button ID="btn_turnover_threeyear" runat="server" Height="26" Class="button"
                                        ValidationGroup="turnover_threeyear" Text="Upload" OnClick="btn_turnover_threeyear_Click" />
                                        <a id="anc_turnover_threeyear" runat="server" target="_blank">
                                            <asp:Image ID="img_turnover_threeyear" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_turnover_threeyear" runat="server" Visible="false" OnClick="lbtn_turnover_threeyear_Click">
                                            <asp:Image ID="Image48" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredturnover_threeyear" runat="server" ValidationGroup="turnover_threeyear"
                                        ControlToValidate="Fup_turnover_threeyear" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_bank_cert" runat="server" visible="false">
                                    <td align="left" valign="middle" colspan="2" style="padding: 0px;">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                            <tr>
                                                <td width="35%" align="right" valign="middle">Valid Bank Solvency Certificate Expire Date
                                                </td>
                                                <td width="65%" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_bank_cert" runat="server"></asp:TextBox>
                                                    <span class="star">(* Date valid up to) </span>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="bank_cert"
                                                        ControlToValidate="txt_bank_cert" ErrorMessage="Enter Bank Solvency Certificate Date"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" valign="middle">
                                                    <a id="anc_sample_file" runat="server" target="_blank" href="writedata/BANK SOLVENCY FORMAT.doc">
                                                        <asp:Label ID="lbl_sample_file" runat="server" Text="(Sample File)" ForeColor="#6666FF"
                                                            Font-Bold="True"></asp:Label></a>&nbsp;&nbsp;
                                                <cc1:CalendarExtender ID="Calendartxt_bank_cert" runat="server" TargetControlID="txt_bank_cert"
                                                    Format="dd/MM/yyyy">
                                                </cc1:CalendarExtender>
                                                    <cc1:MaskedEditExtender ID="MaskedEditExtender5" runat="server" Mask="99/99/9999"
                                                        MaskType="Date" TargetControlID="txt_bank_cert">
                                                    </cc1:MaskedEditExtender>
                                                    Valid Bank Solvency Certificate as per MDL format<span class="star">*</span>
                                                </td>
                                                <td align="left" valign="middle">
                                                    <asp:FileUpload ID="Fup_bank_cert" runat="server" />
                                                    &nbsp;
                                                <asp:Button ID="btn_bank_cert" runat="server" Height="26" Class="button" ValidationGroup="bank_cert"
                                                    Text="Upload" OnClick="btn_bank_cert_Click" />
                                                    <a id="anc_bank_cert" runat="server" target="_blank">
                                                        <asp:Image ID="img_bank_cert" runat="server" Width="25px" Height="24px" /></a>
                                                    <asp:LinkButton ID="lbtn_bank_cert" runat="server" Visible="false" OnClick="lbtn_bank_cert_Click">
                                                        <asp:Image ID="Image49" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                                    </asp:LinkButton>
                                                    <asp:RequiredFieldValidator ID="Requiredbank_cert" runat="server" ValidationGroup="bank_cert"
                                                        ControlToValidate="Fup_bank_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="tr_principal_letter" runat="server" visible="false">
                                    <td align="right" valign="middle">Valid Authorization letter from Principalal<br />
                                        (Applicable for Distributor/Dealers)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_principal_letter" runat="server" />&nbsp;
                                    <asp:Button ID="btn_principal_letter" runat="server" Height="26" Class="button" ValidationGroup="principal_letter"
                                        Text="Upload" OnClick="btn_principal_letter_Click" />
                                        <a id="anc_principal_letter" runat="server" target="_blank">
                                            <asp:Image ID="img_principal_letter" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_principal_letter" runat="server" Visible="false" OnClick="lbtn_principal_letter_Click">
                                            <asp:Image ID="img_remove_principal_letter" runat="server" Width="15px" Height="15px"
                                                ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_major_order_govt" runat="server" visible="false">
                                    <td align="right" valign="middle">5 Major orders executed for GOVT/PSUs/Defence PSU during last 3 years<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_major_order_govt" runat="server" />&nbsp;
                                    <asp:Button ID="btn_major_order_govt" runat="server" Height="26" Class="button" ValidationGroup="major_order_govt"
                                        Text="Upload" OnClick="btn_major_order_govt_Click" />
                                        <a id="anc_major_order_govt" runat="server" target="_blank">
                                            <asp:Image ID="img_major_order_govt" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_major_order_govt" runat="server" Visible="false" OnClick="lbtn_major_order_govt_Click">
                                            <asp:Image ID="Image50" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredmajor_order_govt" runat="server" ValidationGroup="major_order_govt"
                                        ControlToValidate="Fup_major_order_govt" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_performance_cert" runat="server" visible="false">
                                    <td align="right" valign="middle">Performance Reports/Work Done Certificates in respect of 5 Major<br />
                                        Orders executed for GOVT/ PSUs/ Defense PSU during last 3 years<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_performance_cert" runat="server" />&nbsp;
                                    <asp:Button ID="btn_performance_cert" runat="server" Height="26" Class="button" ValidationGroup="performance_cert"
                                        Text="Upload" OnClick="btn_performance_cert_Click" />
                                        <a id="anc_performance_cert" runat="server" target="_blank">
                                            <asp:Image ID="img_performance_cert" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_performance_cert" runat="server" Visible="false" OnClick="lbtn_performance_cert_Click">
                                            <asp:Image ID="Image51" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requiredperformance_cert" runat="server" ValidationGroup="performance_cert"
                                        ControlToValidate="Fup_performance_cert" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_list_plant_man" runat="server" visible="false">
                                    <td align="right" valign="middle" style="border-top: 1px dashed #C6C6C6; border-left: 1px dashed #C6C6C6;">List of Plant &amp; Machineries owned (in case of manufacture)
                                    </td>
                                    <td align="left" valign="middle" style="border-top: 1px dashed #C6C6C6; border-right: 1px dashed #C6C6C6;">
                                        <asp:FileUpload ID="Fup_list_plant_man" runat="server" />&nbsp;
                                    <asp:Button ID="btn_list_plant_man" runat="server" Height="26" Class="button" ValidationGroup="list_plant_man"
                                        Text="Upload" OnClick="btn_list_plant_man_Click" />
                                        <a id="anc_list_plant_man" runat="server" target="_blank">
                                            <asp:Image ID="img_list_plant_man" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_list_plant_man" runat="server" Visible="false" OnClick="lbtn_list_plant_man_Click">
                                            <asp:Image ID="Image52" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_doc49" runat="server" visible="false">
                                    <td colspan="2" align="left" valign="middle" style="padding: 0px;">
                                        <div class="notes" style="margin: 0px;">
                                            <strong style="font-size: 13px;">Not applicable :-</strong>
                                            <br />
                                            (List of plant and machineries owned (In case of manufacturer)) (a) for Central/State
                                        Govt.Statutory Agencies (viz. BARC, Defense Organization)<br />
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
                                        vendors.
                                        </div>
                                    </td>
                                </tr>
                                <tr valign="top" id="tr_rentrecipt_godown" runat="server" visible="false">
                                    <td align="right">Latest Rent Receipts &amp; valuation of stock in case of GO Down/Warehouse<br />
                                        (applicable for Stockiest/service sub-contractor/Trader/Authorised agent)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_rentrecipt_godown" runat="server" />&nbsp;
                                    <asp:Button ID="btn_rentrecipt_godown" runat="server" Height="26" Class="button"
                                        ValidationGroup="rentrecipt_godown" Text="Upload" OnClick="btn_rentrecipt_godown_Click" />
                                        <a id="anc_rentrecipt_godown" runat="server" target="_blank">
                                            <asp:Image ID="img_rentrecipt_godown" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_rentrecipt_godown" runat="server" Visible="false" OnClick="lbtn_rentrecipt_godown_Click">
                                            <asp:Image ID="Image53" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr valign="top" id="tr_qc_pro_adopted" runat="server">
                                    <td align="right">Brief on Quality control procedures adopted<br />
                                        (Not applicable for ISO 9000 firms)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_qc_pro_adopted" runat="server" />&nbsp;
                                    <asp:Button ID="btn_qc_pro_adopted" runat="server" Height="26" Class="button" ValidationGroup="qc_pro_adopted"
                                        Text="Upload" OnClick="btn_qc_pro_adopted_Click" />
                                        <a id="anc_qc_pro_adopted" runat="server" target="_blank">
                                            <asp:Image ID="img_qc_pro_adopted" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_qc_pro_adopted" runat="server" Visible="false" OnClick="lbtn_qc_pro_adopted_Click">
                                            <asp:Image ID="img_remove_qc_pro_adopted" runat="server" Width="15px" Height="15px"
                                                ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr valign="top" id="tr_dgqa_agencies" runat="server" visible="false">
                                    <td align="right">Confirmation letter that firm/company is in a position to supply items duly approved
                                    by DGQA/Lloyds/ABS/IRS/DNVG/Other Third Party Agencies)<span class="star">*</span>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_dgqa_agencies" runat="server" />&nbsp;
                                    <asp:Button ID="btn_dgqa_agencies" runat="server" Height="26" Class="button" ValidationGroup="dgqa_agencies"
                                        Text="Upload" OnClick="btn_dgqa_agencies_Click" />
                                        <a id="anc_dgqa_agencies" runat="server" target="_blank">
                                            <asp:Image ID="img_dgqa_agencies" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_dgqa_agencies" runat="server" Visible="false" OnClick="lbtn_dgqa_agencies_Click">
                                            <asp:Image ID="Image54" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    <asp:RequiredFieldValidator ID="Requireddgqa_agencies" runat="server" ValidationGroup="dgqa_agencies"
                                        ControlToValidate="Fup_dgqa_agencies" ErrorMessage="Please Upload This File"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr valign="top" id="tr_mdl_purchase" runat="server" visible="false">
                                    <td align="right">MDL Purchase Orders executed &amp; Tender Enquiries responded<br />
                                        for the past 3 years<br />
                                        (Applicable in case of renewal of registration)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_mdl_purchase" runat="server" />&nbsp;
                                    <asp:Button ID="btn_mdl_purchase" runat="server" Height="26" Class="button" ValidationGroup="mdl_purchase"
                                        Text="Upload" OnClick="btn_mdl_purchase_Click" />
                                        <a id="anc_mdl_purchase" runat="server" target="_blank">
                                            <asp:Image ID="img_mdl_purchase" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_mdl_purchase" runat="server" Visible="false" OnClick="lbtn_mdl_purchase_Click">
                                            <asp:Image ID="Image6" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr1" runat="server" visible="false">
                                    <td align="left" colspan="2" valign="middle" style="height: 10px;"></td>
                                </tr>
                                <tr id="tr_copy" runat="server">
                                    <td align="left" colspan="2" valign="middle"></td>
                                </tr>
                                <tr id="tr_dtion_per_firm" runat="server" visible="false">
                                    <td align="right" valign="middle" colspan="2">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                            <tr>
                                                <td align="left" valign="middle" colspan="2">
                                                    <b>Vendor has to enclose scanned copies of following Declarations :</b>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td width="35%" align="right" valign="middle">Declaration by the firm/company that the
                                                <br />
                                                    information pertaining to firm/company<br />
                                                    including all enclosures is correct &amp; true to<br />
                                                    the best of your knowledge&amp; belief as on date
                                                </td>
                                                <td width="68%" align="left" valign="middle">
                                                    <asp:FileUpload ID="Fup_dtion_per_firm" runat="server" />&nbsp;
                                                <asp:Button ID="btn_dtion_per_firm" runat="server" Height="26" Class="button" Text="Upload"
                                                    OnClick="btn_dtion_per_firm_Click" />
                                                    <a id="anc_dtion_per_firm" runat="server" target="_blank">
                                                        <asp:Image ID="img_dtion_per_firm" runat="server" Width="25px" Height="24px" />
                                                    </a>
                                                    <asp:LinkButton ID="lbtn_dtion_per_firm" runat="server" Visible="false" OnClick="lbtn_dtion_per_firm_Click">
                                                        <asp:Image ID="Image2" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                                    </asp:LinkButton>&nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr id="tr_blaklistby_govt" runat="server" visible="false">
                                    <td align="right" valign="middle">Declaration by the firm/company that they are not banned/blacklisted by any Govt.
                                    Undertaking. If Undertaking. If banned/blacked by any Govt. Undertaking details
                                    to be furnished.
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_blaklistby_govt" runat="server" />&nbsp;
                                    <asp:Button ID="btn_blaklistby_govt" runat="server" Height="26" Class="button" Text="Upload"
                                        OnClick="btn_blaklistby_govt_Click" />
                                        <a id="anc_blaklistby_govt" runat="server" target="_blank">
                                            <asp:Image ID="img_blaklistby_govt" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_blaklistby_govt" runat="server" Visible="false" OnClick="lbtn_blaklistby_govt_Click">
                                            <asp:Image ID="Image7" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_govt_dept_public" runat="server" visible="false">
                                    <td align="right" valign="middle">Declaration by the firm/company that Proprietor/Partners/Directors individually
                                    or jointly are not associated with any firm /company with which the dealings have
                                    been banned by the state/central<br />
                                        Govt. Departments/ Public Sector Undertaking (Central/State)
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_govt_dept_public" runat="server" />&nbsp;
                                    <asp:Button ID="btn_govt_dept_public" runat="server" Height="26" Class="button" Text="Upload"
                                        OnClick="btn_govt_dept_public_Click" />
                                        <a id="anc_govt_dept_public" runat="server" target="_blank">
                                            <asp:Image ID="img_govt_dept_public" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_govt_dept_public" runat="server" Visible="false" OnClick="lbtn_govt_dept_public_Click">
                                            <asp:Image ID="Image8" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_mdl_personnel_servent" runat="server" visible="false">
                                    <td align="right" valign="middle">Declaration / undertaking by the firm/company not to employ directly or indirectly
                                    MDL Personnel /Any Govt. Servants dismissed from service in Firms/companies business
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_mdl_personnel_servent" runat="server" />&nbsp;
                                    <asp:Button ID="btn_mdl_personnel_servent" runat="server" Height="26" Class="button"
                                        Text="Upload" OnClick="btn_mdl_personnel_servent_Click" />
                                        <a id="anc_mdl_personnel_servent" runat="server" target="_blank">
                                            <asp:Image ID="img_mdl_personnel_servent" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_mdl_personnel_servent" runat="server" Visible="false" OnClick="lbtn_mdl_personnel_servent_Click">
                                            <asp:Image ID="Image9" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_contractor_mdl_work" runat="server" visible="false">
                                    <td align="right" valign="middle">Declaration by the firm/company that registration, as MDL Contractor does not carry
                                    it, the right to business from MDL Works
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_contractor_mdl_work" runat="server" />&nbsp;
                                    <asp:Button ID="btn_contractor_mdl_work" runat="server" Height="26" Class="button"
                                        Text="Upload" OnClick="btn_contractor_mdl_work_Click" />
                                        <a id="anc_contractor_mdl_work" runat="server" target="_blank">
                                            <asp:Image ID="img_contractor_mdl_work" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_contractor_mdl_work" runat="server" Visible="false" OnClick="lbtn_contractor_mdl_work_Click">
                                            <asp:Image ID="Image10" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_contractor_mdl" runat="server" visible="false">
                                    <td align="right" valign="middle">Declaration by firm/company that they will not get themselves enlisted as contractor/s
                                    in the undertaking (MDL) under more than one Name
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_contractor_mdl" runat="server" />&nbsp;
                                    <asp:Button ID="btn_contractor_mdl" runat="server" Height="26" Class="button" Text="Upload"
                                        OnClick="btn_contractor_mdl_Click" />
                                        <a id="anc_contractor_mdl" runat="server" target="_blank">
                                            <asp:Image ID="img_contractor_mdl" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_contractor_mdl" runat="server" Visible="false" OnClick="lbtn_contractor_mdl_Click">
                                            <asp:Image ID="Image11" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                                <tr id="tr_relative_par_firm" runat="server" visible="false">
                                    <td align="right" valign="middle">If Directors or relatives have more than 50% stake in share holding of other companies
                                    or partnership firms or proprietary firms, list of such Directors and their relatives
                                    indicating names and addresses of such companies or partnership firms or proprietary
                                    firms to be attached
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:FileUpload ID="Fup_relative_par_firm" runat="server" />&nbsp;
                                    <asp:Button ID="btn_relative_par_firm" runat="server" Height="26" Class="button"
                                        Text="Upload" OnClick="btn_relative_par_firm_Click" />
                                        <a id="anc_relative_par_firm" runat="server" target="_blank">
                                            <asp:Image ID="img_relative_par_firm" runat="server" Width="25px" Height="24px" />
                                        </a>
                                        <asp:LinkButton ID="lbtn_relative_par_firm" runat="server" Visible="false" OnClick="lbtn_relative_par_firm_Click">
                                            <asp:Image ID="Image12" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                        </asp:LinkButton>&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                    <a href="documents.asp"></a>
                                    <asp:Button ID="btn_submit" runat="server" class="button" Text="Save" OnClick="btn_submit_Click" />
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
