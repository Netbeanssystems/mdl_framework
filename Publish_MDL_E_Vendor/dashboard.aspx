<%@ Page Language="C#" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="dashboard"
    ValidateRequest="false" Title="Dashboard :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Dashboard :: Vendor Registration :: Mazagon Dock Limited</title>
    <%--Added by akash--%>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
    <link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>
    <!-- according menu -->
    <script type="text/javascript" src="js/according.js"></script>
    <script type="text/javascript" src="js/datepicker.js"></script>
    <!-- according menu -->
    <style type="text/css">
        .progress-bar {
            list-style: none;
            margin: 0;
            padding: 0;
            /*overflow: hidden;*/
        }

            .progress-bar li {
                float: left;
                background: #ddd;
                padding: 10px 10px 10px 20px;
                position: relative;
                color: #222;
            }

                .progress-bar li:before {
                    content: " ";
                    display: block;
                    width: 0;
                    height: 0;
                    border-top: 20px solid transparent;
                    border-bottom: 20px solid transparent;
                    border-left: 10px solid white;
                    position: absolute;
                    top: 50%;
                    margin-top: -20px;
                    margin-left: 1px;
                    left: 100%;
                    z-index: 1;
                }

                .progress-bar li:after {
                    content: " ";
                    display: block;
                    width: 0;
                    height: 0;
                    border-top: 20px solid transparent;
                    border-bottom: 20px solid transparent;
                    border-left: 10px solid #ddd;
                    position: absolute;
                    top: 50%;
                    margin-top: -20px;
                    left: 100%;
                    z-index: 2;
                }

                .progress-bar li.activetab {
                    border-color: #5cb85c !important;
                    color: #fff !important;
                    background: #5cb85c !important;
                }

                    .progress-bar li.activetab:after {
                        border-left: 10px solid #5cb85c;
                    }

                .progress-bar li.discrepancytab {
                    border-color: #ff0000 !important;
                    color: #fff !important;
                    background: #ff0000 !important;
                }

                    .progress-bar li.discrepancytab:after {
                        border-left: 10px solid #ff0000;
                    }



                .progress-bar li.replytab {
                    border-color: #fad912 !important;
                    color: black !important;
                    background: #fad912 !important;
                }

                    .progress-bar li.replytab:after {
                        border-left: 10px solid #fad912;
                    }
    </style>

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
    <form id="form1" runat="server">
        <div id="menu" runat="server">
            <!--#include file="inc/menu.asp" -->
        </div>
        <div id="Renew_menu" runat="server" visible="false">
            <!--#include file="inc/Dashboard_Renew_menu.asp" -->
        </div>

        <div id="dashboard_menu" runat="server" visible="false">
            <!--#include file="inc/Dashboard_menu.asp" -->
        </div>
        <div id="main-content">
            <br />
            <div style="float: right; color: black;">
                Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
            </div>
            <br />

            <div id="main-content-inner">
                <div class="content-grid">
                    <fieldset>

                        <legend>WELCOME </legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="tr_msg" runat="server">
                                <td align="left" colspan="4">
                                    <asp:Label ID="lbl_msg" runat="server" Text="YOUR VENDOR REGISTRATION IS PENDING,TO COMPLETE THE REGISTRATION PROCESS "
                                        ForeColor="Red" Visible="false"></asp:Label>
                                    <a id="anc_reg" href="organization_information.aspx" runat="server" style="color: #0000FF"
                                        visible="false">Click Here </a>
                                </td>
                            </tr>
                            <tr id="tr_status" runat="server" visible="false">
                                <td align="left" colspan="4">
                                    <asp:Label ID="lbl_status" runat="server" ForeColor="Red" Visible="true"> </asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_renewal_msg" runat="server" visible="false">
                                <td align="left" colspan="4">
                                    <asp:Label ID="lbl_renew_msg" runat="server" Text="YOU CAN RENEW YOUR VENDOR REGISTRATION BEFORE SIX MONTH (180 DAYS) AND AFTER TILL 3 YEAR OF EXPIRY DATE"
                                        ForeColor="Red" Visible="true"></asp:Label>
                                    <a id="anc_renew_reg" href="organization_information_ren.aspx" runat="server" style="color: #0000FF"
                                        visible="true">Click Here </a>
                                    <asp:Label ID="lbl_renewtext" runat="server" Text=" TO RENEW REGISTRATION" ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_msg1" runat="server">
                                <td align="left" colspan="11">
                                    <div class="error_box" runat="server" id="error" visible="false">
                                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                                    </div>
                                    <div class="valid_box" runat="server" id="success" visible="false">
                                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                                    </div>
                                </td>
                            </tr>
                            <tr id="tr_download_certificate" runat="server" visible="false">
                                <td align="left" colspan="11">
                                    <div class="Download_box" runat="server" id="div_download_certificate" visible="true">
                                        <a id="href_vendor_certificate" target="_blank" href="vendor_certificate.aspx" runat="server">Click here</a> To View / Download Certificate
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td height="10" align="left" colspan="6"></td>
                            </tr>

                            <tr>
                                <td align="left" class="notes">
                                    <strong>Vendor Code</strong>
                                </td>
                                <td align="left">
                                    <strong>&nbsp; &nbsp;<asp:Label ID="lbl_vendor_code1" runat="server"></asp:Label></strong>
                                </td>
                                <td align="left" class="notes">
                                    <strong>Vendor Name</strong>
                                </td>
                                <td align="left">
                                    <strong>&nbsp; &nbsp;<asp:Label ID="lbl_vendor_name1" runat="server"></asp:Label></strong>
                                </td>
                                <td align="left">&nbsp;
                                </td>
                                <td align="left">&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td height="10" align="left" colspan="6"></td>
                            </tr>
                            <tr>
                                <td align="left" class="notes">
                                    <strong>Application Date</strong>
                                </td>
                                <td align="left">
                                    <strong>&nbsp; &nbsp;<asp:Label ID="lbl_Registration_Date" runat="server"></asp:Label></strong>
                                </td>
                                <td align="left" class="notes">
                                    <strong>Registration Status</strong>
                                </td>
                                <td align="left">
                                    <strong>&nbsp; &nbsp;<asp:Label ID="lbl_Registration_Status" runat="server"></asp:Label></strong>
                                </td>
                                <td align="left" class="notes">
                                    <strong>Expiry Date</strong>
                                </td>
                                <td align="left">
                                    <strong>&nbsp; &nbsp;<asp:Label ID="lbl_VendorExpiry_Date" runat="server"></asp:Label>
                                    </strong>
                                </td>
                                <td align="left">&nbsp;
                                </td>

                            </tr>
                            <tr>
                                <td height="5" align="left" colspan="6"></td>
                            </tr>
                            <tr id="login_dates" runat="server">
                                <td align="left" class="notes">
                                    <strong>Registration Date</strong>
                                </td>
                                <td align="left">
                                    <strong>&nbsp; &nbsp;<asp:Label ID="lbl_reg_date" runat="server"></asp:Label></strong>
                                </td>
                                <td align="left" class="notes">
                                    <strong>Expiry Date</strong>
                                </td>
                                <td align="left">
                                    <strong>&nbsp; &nbsp;<asp:Label ID="lbl_Expiry_Date" runat="server"></asp:Label></strong>
                                </td>
                                <td></td>
                                <td></td>
                            </tr>
                        </table>
                    </fieldset>


                    <fieldset>
                        <legend>Process Bar</legend>
                        <div>
                            <ul class="progress-bar">
                                <li id="step_online_registration" runat="server" class="activetab">Online Registration</li>
                                <li id="form_received" runat="server" class="deactivetab">Form Received</li>
                                <li id="verification_done" runat="server" class="deactivetab">Verification Done</li>
                                <li id="vendor_authentication" runat="server" class="deactivetab">Vendor Authentication Done</li>
                                <li id="vendor_code_created" runat="server" class="deactivetab">Vendor Code Created</li>
                                <div class="clear"></div>
                            </ul>
                        </div>
                    </fieldset>

                    <fieldset>
                        <legend>Instructions to Vendors </legend>
                        <ul>
                            <li>Vendor Registration form completed in all respect will only be considered by MDL
                            for processing the registration.</li>
                            <li>Submission of all details / Valid documents are Mandatory &amp; incomplete form
                            , Details &amp; non submission of valid documents will lead to rejection of application
                            for registration.</li>
                            <li>Registration shall be at the discretion of <strong>MAZAGON DOCK SHIPBUILDERS LIMITED.</strong></li>
                            <li>Application made for registration is not transferable.</li>
                            <li>In the event it transpires later that False declarations /invalid documents were
                            furnished at the time of applying for registration, the registration of the firm/company
                            is liable for cancellation without any notice.</li>
                            <li>If Directors or relatives have more than 50% stake in share holding of other companies
                            or partnership firms or proprietary firms, list of such Directors and their relatives
                            indicating names and addresses of such companies or partnership firms or proprietary
                            firms to be attached.</li>
                            <li>After Complete Scrutiny of Application and Documents, Firm required to produce original documents for Verification.</li>
                            <li>All the documents should be in the English Version Only.</li>

                        </ul>
                    </fieldset>
                </div>
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
