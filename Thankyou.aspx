<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Thankyou.aspx.cs" Inherits="Thankyou" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
    <style>
        @media only screen and (max-width: 800px) {

            /* Force table to not be like tables anymore */
            #no-more-tables table,
            #no-more-tables thead,
            #no-more-tables tbody,
            #no-more-tables th,
            #no-more-tables td,
            #no-more-tables tr {
                display: block;
            }

                /* Hide table headers (but not display: none;, for accessibility) */
                #no-more-tables thead tr {
                    position: absolute;
                    top: -9999px;
                    left: -9999px;
                }

            #no-more-tables tr {
                border: 1px solid #ccc;
            }

            #no-more-tables td {
                /* Behave  like a "row" */
                border: none;
                border-bottom: 1px solid #eee;
                position: relative;
                padding-left: 50%;
                white-space: normal;
                text-align: left;
            }

                #no-more-tables td:before {
                    /* Now like a table header */
                    position: absolute;
                    /* Top/left values mimic padding */
                    top: 6px;
                    left: 6px;
                    width: 45%;
                    padding-right: 10px;
                    white-space: nowrap;
                    text-align: left;
                    font-weight: bold;
                }

                /*
	Label the data
	*/
                #no-more-tables td:before {
                    content: attr(data-title);
                }
        }
    </style>
    <style type="text/css">
        .style1 {
            height: 25px;
        }

        .style2 {
            height: 30px;
        }

        .break {
            page-break-after: always;
        }

        .colored-table th {
            background: #efefef;
        }
    </style>
    <style type="text/css">
        #divApplicantData {
            position: relative;
        }

            #divApplicantData #watermark {
                color: #d0d0d0;
                font-size: 80px;
                -webkit-transform: rotate(-45deg);
                -moz-transform: rotate(-45deg);
                position: absolute;
                z-index: -1;
                top: 3%;
                left: 10%;
                right: 20%;
                opacity: 0.4;
                font-weight: bold;
            }

        .table_C {
            font-family: Verdana, Geneva, sans-serif;
            font-size: 20px;
        }
    </style>
    <script type="text/javascript" language="javascript">
        function CallPrint(strid) {
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="margin-top: 80px;">
            <div class="row gap-4">
                <div class="col-md-12 text-center">
                    <img src="assets/images/checklogo.png" height="80" alt="Logo" />
                </div>
                <div class="col-md-12">
                    <h5 class="text-center">Thank you for your payment. Your payment is received successfully.
                    </h5>
                    <h5 class="text-center">
                        <%--We would like to acknowledge your payment. Please <asp:LinkButton ID="lnkbutton1" runat="server" Text="click" OnClientClick="return CallPrint('divApplicantData');"></asp:LinkButton> to download payment receipt.--%>
                 We would like to acknowledge your payment. Please
                        <asp:LinkButton ID="lnkbutton" runat="server" Text="click" OnClick="lnkbutton_Click"></asp:LinkButton>
                        to download payment receipt. 
                    </h5>
                </div>
                <div id="no-more-tables">
                    <table class="col-md-12 table table-bordered">
                        <thead class="cf">
                            <tr>
                                <th>Order Number</th>
                                <th>Transaction No.</th>
                                <th class="numeric">Bank Payment Status</th>
                                <th class="numeric">Transaction Date and Time</th>
                                <th class="numeric">Amount</th>
                                <th class="numeric">Currency Code</th>

                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td data-title="Code">
                                    <asp:Label ID="lblordernum" runat="server"></asp:Label></td>
                                <td data-title="Company">
                                    <asp:Label ID="lbltrannum" runat="server"></asp:Label></td>
                                <td data-title="Price" class="numeric">
                                    <asp:Label ID="lblstatus" runat="server"></asp:Label></td>
                                <td data-title="Change" class="numeric">
                                    <asp:Label ID="lbldate" runat="server"></asp:Label></td>
                                <td data-title="Change %" class="numeric">
                                    <asp:Label ID="lblamount" runat="server"></asp:Label></td>
                                <td data-title="Open" class="numeric">
                                    <asp:Label ID="lblcurrency" runat="server"></asp:Label></td>

                            </tr>

                        </tbody>
                    </table>
                </div>
                <h5 class="text-center">
                    <asp:Button ID="btnredirect" runat="server" OnClick="btnredirect_Click" class="btn btn-primary" Text="Home Page" />
                </h5>
            </div>
            <%--  <div class="row">
        <p class="bg-success" style="padding:10px;margin-top:20px"><small><a href="http://elvery.net/demo/responsive-tables/#no-more-tables" target="_blank">Link</a> to original article</small></p>
    </div>--%>
        </div>
        <td align="right" valign="top" style="padding-top: 20px;">
            <%-- <asp:Button ID="btnDownloadpdf" runat="server" Text="Print Form" OnClientClick="return CallPrint('divApplicantData');" CssClass="button" />--%>
        </td>
        <div id="divApplicantData" style="width: 60%; border: 2px solid #999999; margin: auto;" runat="server" hidden="hidden">
            <%--<div id="watermark" runat="server">
                  <p align="center">Payment Reciept</p>
               </div>--%>
            <div style="padding: 20px; border-bottom: 2px solid #b7b7ee;">
                <p style="font-size: 26px; margin-left: 200px; font-family: 'Roboto';">
                    <strong>Mazagon Dock Shipbuilders Limited.<br />
                        Dockyard Road, Mumbai - 400010</strong>
                </p>
            </div>
            <div style="padding: 20px;">
                <h1 style="margin-left: 300px; font-size: 20px;">Fee Receipt</h1>
            </div>
            <table border="1" cellpadding="5" cellspacing="0" style="font-family: 'Roboto'; font-size: 14px; width: 85%; border: 2px solid #999999; margin: auto; margin-top: 20px; margin-bottom: 20px;">
                <tr>
                    <td width="27%" align="right"><strong>Transaction ID </strong>
                    </td>
                    <td width="25%" align="left">
                        <asp:Label ID="lbltransactionid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Transaction Date and Time </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltrandate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="tr_physicalDisabilityType" runat="server">
                    <td align="right"><strong>Bank Reference Number </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblbankrefrence" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="tr_percentageDisability" runat="server">
                    <td align="right"><strong>Amount </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblamount1" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>Advertisement No. </strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lbladvertisementnumber" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Name of Applicant </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblapplicantname" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Post Applied For </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblpostappiedfor" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Job Registration Number </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbljobregisnum" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Category </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblcategory" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Date of Birth </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbldateofbirth" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Application Submission Date & Time </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblapplicationsubmissiondate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Mobile No. </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblmobile" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>Email ID </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblemailid" runat="server"></asp:Label>
                    </td>
                </tr>

            </table>
            <p style="font-size: 20px; margin-left: 60px;">Please take a printout of this receipt and retain it for your own record and future reference.</p>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <p style="font-size: 20px; margin-left: 100px; font-family: 'Roboto';">This is computer generated payment receipt. No signature is requiered.</p>
        </div>

        <div id="divHRPRMSData" style="width: 60%; border: 2px solid #999999; margin: auto;" runat="server" hidden="hidden">
            <div style="padding: 20px; border-bottom: 2px solid #b7b7ee;">
                <p style="font-size: 26px; margin-left: 200px; font-family: 'Roboto';">
                    <strong>Mazagon Dock Shipbuilders Limited.<br />
                        Dockyard Road, Mumbai - 400010</strong>
                </p>
            </div>
            <div style="padding: 20px;">
                <h1 style="margin-left: 300px; font-size: 20px;">Fee Receipt</h1>
            </div>
            <table border="1" cellpadding="5" cellspacing="0" style="font-family: 'Roboto'; font-size: 14px; width: 85%; border: 2px solid #999999; margin: auto; margin-top: 20px; margin-bottom: 20px;">
                <tr>
                    <td align="right" class="style1"><strong>TRANSACTION ID</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblhrprmspaymentid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>TRANSACTION DATE AND TIME</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblhrprmspaymentdate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>BANK REFERENCE NUMBER</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblhrprmstransactionid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>AMOUNT</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsamount" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>PAYMENT STATUS</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsstatus" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>EMPLOYEE CATEGORY</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsempcategory" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="27%" align="right"><strong>EMPLOYEE NAME</strong>
                    </td>
                    <td width="25%" align="left">
                        <asp:Label ID="lblhrprmempname" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>EMPLOYEE NUMBER</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmempnum" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>POST RETIREMENT MEDICAL SCHEME</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsempcategorymedicalscheme" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>DATE OF RETIREMENT</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsdop" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>SCHEME FOR</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsscheme" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>SPOUSE NAME (FOR SPOUSE/BOTH)</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsspousename" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>MOBILE NUMBER</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsmobile" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>EMAIL ID</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsemail" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>RESIDENTIAL ADDRESS</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsaddress" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>PINCODE</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmspincode" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>REGISTRATION FEE</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsregamount" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>REMARKS</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmsremarks" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>SUBMISSION DATE & TIME</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblhrprmscreatedate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <p style="font-size: 20px; margin-left: 60px;">Please take a printout of this receipt and retain it for your own record and future reference.</p>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <p style="font-size: 20px; margin-left: 100px; font-family: 'Roboto';">This is computer generated payment receipt. No signature is requiered.</p>
        </div>

        <div id="divSECURITYPASSFEEData" style="width: 60%; border: 2px solid #999999; margin: auto;" runat="server" hidden="hidden">
            <div style="padding: 20px; border-bottom: 2px solid #b7b7ee;">
                <p style="font-size: 26px; margin-left: 200px; font-family: 'Roboto';">
                    <strong>Mazagon Dock Shipbuilders Limited.<br />
                        Dockyard Road, Mumbai - 400010</strong>
                </p>
            </div>
            <div style="padding: 20px;">
                <h1 style="margin-left: 300px; font-size: 20px;">Fee Receipt</h1>
            </div>
            <table border="1" cellpadding="5" cellspacing="0" style="font-family: 'Roboto'; font-size: 14px; width: 85%; border: 2px solid #999999; margin: auto; margin-top: 20px; margin-bottom: 20px;">
                <tr>
                    <td align="right" class="style1"><strong>TRANSACTION ID</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblsecuritypassfeepaymentid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>TRANSACTION DATE AND TIME</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblsecuritypassfeepaymentdate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>BANK REFERENCE NUMBER</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblsecuritypassfeetransactionid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>AMOUNT</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeeamount" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>PAYMENT STATUS</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeestatus" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>PO NO.</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeepono" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="27%" align="right"><strong>VENDOR NAME</strong>
                    </td>
                    <td width="25%" align="left">
                        <asp:Label ID="lblsecuritypassfeevendorname" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>SUPERVISOR NAME</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeesupervisorname" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>PASS TYPE</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeepasstype" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>REMARKS (For Pass Type - Others)</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeeremarksforpass" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>NO. OF PASSES TO BE ISSUED</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeenumberofissue" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>MOBILE NUMBER</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeemobile" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="tr4" runat="server">
                    <td align="right"><strong>EMAIL ID</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lblsecuritypassfeeemail" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>AMOUNT</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblsecuritypassfeesecurityamount" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>REMARKS</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblsecuritypassfeesecurityremarks" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>SUBMISSION DATE & TIME</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lblsecuritypassfeesecuritycreatedate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <p style="font-size: 20px; margin-left: 60px;">Please take a printout of this receipt and retain it for your own record and future reference.</p>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <p style="font-size: 20px; margin-left: 100px; font-family: 'Roboto';">This is computer generated payment receipt. No signature is requiered.</p>
        </div>

        <div id="divTENDERData" style="width: 60%; border: 2px solid #999999; margin: auto;" runat="server" hidden="hidden">
            <div style="padding: 20px; border-bottom: 2px solid #b7b7ee;">
                <p style="font-size: 26px; margin-left: 200px; font-family: 'Roboto';">
                    <strong>Mazagon Dock Shipbuilders Limited.<br />
                        Dockyard Road, Mumbai - 400010</strong>
                </p>
            </div>
            <div style="padding: 20px;">
                <h1 style="margin-left: 300px; font-size: 20px;">Fee Receipt</h1>
            </div>
            <table border="1" cellpadding="5" cellspacing="0" style="font-family: 'Roboto'; font-size: 14px; width: 85%; border: 2px solid #999999; margin: auto; margin-top: 20px; margin-bottom: 20px;">
                <tr>
                    <td align="right" class="style1"><strong>TRANSACTION ID</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lbltenderpaymentid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>TRANSACTION DATE AND TIME</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lbltenderpaymentdate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="style1"><strong>BANK REFERENCE NUMBER</strong>
                    </td>
                    <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lbltendertransactionid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>AMOUNT</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltenderamount" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>PAYMENT STATUS</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltenderstatus" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>TENDER NO/PURCHASE ORDER NO</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltenderno" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>VENDOR NAME/VENDOR CODE </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendervendornameorcode" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>VENDOR PAN</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendervendorpan" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>VENDOR REPRSENTATIVE NAME</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendervendorrepresentativename" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>VENDOR ADDRESS</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendervendoraddress" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>PAYMENT PURPOSE </strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltenderpaymentpupose" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>MDL EXECUTIVE NAME</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendermdlexecutivename" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>VENDOR MOBILE NUMBER</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendervendormobilenumber" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>EMAIL ID</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltenderemailid" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>AMOUNT</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendertenderamount" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>REMARKS</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltenderremarks" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right"><strong>SUBMISSION DATE & TIME</strong>
                    </td>
                    <td align="left">
                        <asp:Label ID="lbltendercreatedate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <p style="font-size: 20px; margin-left: 60px;">Please take a printout of this receipt and retain it for your own record and future reference.</p>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <p style="font-size: 20px; margin-left: 100px; font-family: 'Roboto';">This is computer generated payment receipt. No signature is requiered.</p>
        </div>
    </form>
</body>
</html>
