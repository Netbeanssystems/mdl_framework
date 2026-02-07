<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Download_Challan.aspx.cs"
    Inherits="MDLJobPortal2016_Download_Challan" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Print Challan</title>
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
    <style type="text/css">
        .auto-style1 {
            width: 214px;
        }

        .auto-style3 {
            height: 27px;
        }
    </style>
    <style type="text/css" media="print">
        @media print {
            @page {
                size: landscape;
                margin: 0mm;
            }
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table width="1250" border="0" align="center" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="right" valign="top" style="padding-top: 20px;">
                        <a onclick="return CallPrint('printDiv');" style="cursor: pointer;">
                            <img src="images/1.png" alt="Print" height="40" align="absmiddle" />Print Form</a>
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top" style="padding-top: 20px; padding-bottom: 20px;">
                        <div id="printDiv">
                            <table width="80%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="center" valign="top">
                                        <table width="400px" border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td colspan="2" valign="middle" style="border: solid 1px #C0C0C0; padding: 5px;">
                                                    <img src="images/SBI_Banks.jpg" style="width: 390px; height: 90px" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" valign="middle" style="border: solid 1px #C0C0C0; padding: 5px;">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                                        <tr>
                                                            <td height="25" colspan="2" align="center" style="font-size: 12px; font-family: verdana;">
                                                                <b>STATE BANK OF INDIA</b>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Advertisement No:&nbsp;&nbsp;
                                                                <asp:Label ID="lblAdvertisementNoTab1" runat="server"></asp:Label></strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" align="center" style="font-size: 11px; font-family: verdana;">Paid into the Credit of MDL A/C No. 34413274176 at
                                                            <br>
                                                                State Bank of India, Code No: 09054, MDL PAN No: AAACM8029J.
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Details to be filled by the Candidate (in BLOCK letters)</strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                    <tr>
                                                                        <td width="60%" align="left" valign="top">&nbsp;
                                                                        </td>
                                                                        <td align="left" valign="top" style="font-size: 12px; font-family: verdana;">Date &nbsp;: <strong>
                                                                            <asp:Label ID="lblDate" runat="server"></asp:Label>
                                                                        </strong>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;"
                                                                class="auto-style3">Mr./Ms. <strong>
                                                                    <asp:Label ID="lblName" runat="server"></asp:Label>
                                                                </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="40" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td>Date of Birth
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneDay1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneDay2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneMonth1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneMonth2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneYear1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneYear2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneYear3" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabOneYear4" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;">Post Applied for : <strong>
                                                                <asp:Label ID="lblPostName" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Details to be filled by Branch</strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;">Branch Name : <strong>
                                                                <asp:Label ID="lblBranch" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="top" align="left" style="font-size: 12px; font-family: verdana;">Branch Code : <strong>
                                                                <asp:Label ID="lblBranchCode" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="top" align="left" style="font-size: 12px; font-family: verdana;">Journal No. : <strong>
                                                                <asp:Label ID="lblJournalNo" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="40" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td>Date of Remittance :
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="100" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Employment Application Fee:
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblApplicationFees" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Bank Charge :
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblBankCharges" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Total Payable :
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblTotalPayable" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="100" colspan="2" valign="top">
                                                    <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                        <tr>
                                                            <td align="left" valign="bottom" height="85" style="font-size: 12px; font-family: verdana;"
                                                                class="auto-style1">Signature of the Remitter
                                                            </td>
                                                            <td align="left" height="85" valign="bottom" style="font-size: 12px; font-family: verdana;"
                                                                class="auto-style1">Signature of the authorized Official with Branch Seal</td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;"><strong>For the Fee receiving Branch of SBI</strong>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;">1. Branch should collect
                                                    <asp:Label ID="lblBankCharges1Tab1" runat="server"></asp:Label>
                                                    extra (total of
                                                    <asp:Label ID="lblApplicationFeesTab1" runat="server"></asp:Label>
                                                    +
                                                    <asp:Label ID="lblBankCharges2Tab1" runat="server"></asp:Label>=<asp:Label ID="lblTotalPayableTab1" runat="server"></asp:Label>) from the remitter as bank charges and to be credited to the branch commission account, in accordance with CGM, Mumbai sanction Ref. No. SME/1/1071 dt. 15.03.2014
                                                </td>
                                            </tr>
                                             
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;">2. Branch should write the Branch Name, Branch Code, Journal No. & Date of remittance invariably and hand over both the MDL’s copy & Candidate’s copy to the remitter duly signed.
                                                    <br />
                                                    Last Date of Remitting Processing Fee is
                                                    <asp:Label ID="lbl_Last_date_applyTab1" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="25" align="center" valign="middle" class="cut">
                                        <img src="images/cut.JPG" width="13" height="860" alt="" />
                                    </td>
                                    <td align="center" valign="top">
                                        <table width="400px" border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td colspan="2" valign="middle" style="border: solid 1px #C0C0C0; padding: 5px;">
                                                    <img src="images/SBI_Candiate.jpg" style="width: 390px; height: 90px" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" valign="middle" style="border: solid 1px #C0C0C0; padding: 5px;">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                                        <tr>
                                                            <td height="25" colspan="2" align="center" style="font-size: 12px; font-family: verdana;">
                                                                <b>STATE BANK OF INDIA</b>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Advertisement No:&nbsp;&nbsp;
                                                                <asp:Label ID="lblAdvertisementNoTab2" runat="server"></asp:Label></strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" align="center" style="font-size: 11px; font-family: verdana;">Paid into the Credit of MDL A/C No. 34413274176 at
                                                            <br>
                                                                State Bank of India, Code No: 09054, MDL PAN No: AAACM8029J.
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Details to be filled by the Candidate (in BLOCK letters)</strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                    <tr>
                                                                        <td width="60%" align="left" valign="top">&nbsp;
                                                                        </td>
                                                                        <td align="left" valign="top" style="font-size: 12px; font-family: verdana;">Date &nbsp;: <strong>
                                                                            <asp:Label ID="lblDate2" runat="server"></asp:Label>
                                                                        </strong>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;"
                                                                class="auto-style3">Mr./Ms. <strong>
                                                                    <asp:Label ID="lblName2" runat="server"></asp:Label>
                                                                </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="40" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td>Date of Birth
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoDay1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoDay2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoMonth1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoMonth2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoYear1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoYear2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoYear3" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabTwoYear4" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;">Post Applied for : <strong>
                                                                <asp:Label ID="lblPostName2" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Details to be filled by Branch</strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;">Branch Name : <strong>
                                                                <asp:Label ID="lblBranch2" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="top" align="left" style="font-size: 12px; font-family: verdana;">Branch Code : <strong>
                                                                <asp:Label ID="lblBranchCode2" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="top" align="left" style="font-size: 12px; font-family: verdana;">Journal No. : <strong>
                                                                <asp:Label ID="lblJournalNo2" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="40" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td>Date of Remittance :
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="100" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Employment Application Fee:
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblApplicationFees2" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Bank Charge :
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblBankCharges2" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Total Payable :
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblTotalPayable2" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="100" colspan="2" valign="top">
                                                    <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                        <tr>
                                                            <td align="left" valign="bottom" height="85" style="font-size: 12px; font-family: verdana;"
                                                                class="auto-style1">Signature of the Remitter
                                                            </td>
                                                            <td align="left" height="85" valign="bottom" style="font-size: 12px; font-family: verdana;">Signature of the authorized Official with Branch Seal</td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;"><strong>For the Fee receiving Branch of SBI</strong>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;">1. Branch should collect
                                                    <asp:Label ID="lblBankCharges1Tab2" runat="server"></asp:Label>
                                                    extra (total of
                                                    <asp:Label ID="lblApplicationFeesTab2" runat="server"></asp:Label>
                                                    +
                                                    <asp:Label ID="lblBankCharges2Tab2" runat="server"></asp:Label>=<asp:Label ID="lblTotalPayableTab2" runat="server"></asp:Label>) from the remitter as bank charges and to be credited to the branch commission account, in accordance with CGM, Mumbai sanction Ref. No. SME/1/1071 dt. 15.03.2014
                                                </td>
                                            </tr>
                                           
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;">2. Branch should write the Branch Name, Branch Code, Journal No. & Date of remittance invariably and hand over both the MDL’s copy & Candidate’s copy to the remitter duly signed.
                                                    <br />
                                                    Last Date of Remitting Processing Fee is
                                                    <asp:Label ID="lbl_Last_date_applyTab2" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                        `
                                    </td>
                                    <td width="25" align="center" valign="middle" class="cut">
                                        <img src="images/cut.JPG" width="13" height="860" alt="" />
                                    </td>
                                    <td align="center" valign="top">
                                        <table width="400px" border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td colspan="2" valign="middle" style="border: solid 1px #C0C0C0; padding: 5px;">
                                                    <img src="images/SBI_MDL.jpg" style="width: 390px; height: 90px" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" valign="middle" style="border: solid 1px #C0C0C0; padding: 5px;">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                                        <tr>
                                                            <td height="25" colspan="2" align="center" style="font-size: 12px; font-family: verdana;">
                                                                <b>STATE BANK OF INDIA</b>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Advertisement No:&nbsp;&nbsp;
                                                                <asp:Label ID="lblAdvertisementNoTab3" runat="server"></asp:Label></strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" align="center" style="font-size: 11px; font-family: verdana;">Paid into the Credit of MDL A/C No. 34413274176 at
                                                            <br>
                                                                State Bank of India, Code No: 09054, MDL PAN No: AAACM8029J.
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Details to be filled by the Candidate (in BLOCK letters)</strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                    <tr>
                                                                        <td width="60%" align="left" valign="top">&nbsp;
                                                                        </td>
                                                                        <td align="left" valign="top" style="font-size: 12px; font-family: verdana;">Date &nbsp;: <strong>
                                                                            <asp:Label ID="lblDate3" runat="server"></asp:Label>
                                                                        </strong>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;"
                                                                class="auto-style3">Mr./Ms. <strong>
                                                                    <asp:Label ID="lblName3" runat="server"></asp:Label>
                                                                </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="40" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td>Date of Birth
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeDay1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeDay2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeMonth1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeMonth2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeYear1" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeYear2" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeYear3" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td align="center">
                                                                            <asp:Label ID="lblTabThreeYear4" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;">Post Applied for : <strong>
                                                                <asp:Label ID="lblPostName3" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="2" style="font-size: 11px; font-family: verdana;">
                                                                <strong>Details to be filled by Branch</strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="middle" align="left" style="font-size: 12px; font-family: verdana;">Branch Name : <strong>
                                                                <asp:Label ID="lblBranch3" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="top" align="left" style="font-size: 12px; font-family: verdana;">Branch Code : <strong>
                                                                <asp:Label ID="lblBranchCode3" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" valign="top" align="left" style="font-size: 12px; font-family: verdana;">Journal No. : <strong>
                                                                <asp:Label ID="lblJournalNumber3" runat="server"></asp:Label>
                                                            </strong>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="40" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td>Date of Remittance :
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                        <td>&nbsp;
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="100" colspan="2" valign="top">
                                                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Employment Application Fee:
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblApplicationFees3" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Bank Charge :
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblBankCharges3" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;" class="auto-style1">Total Payable :
                                                                        </td>
                                                                        <td align="left" valign="middle">
                                                                            <img src="images/rupee_icon.jpg" width="10" height="12" alt="" />
                                                                            <asp:Label ID="lblTotalPayable3" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="100" colspan="2" valign="top">
                                                    <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                                        <tr>
                                                            <td align="left" valign="bottom" height="85" style="font-size: 12px; font-family: verdana;"
                                                                class="auto-style1">Signature of the Remitter
                                                            </td>
                                                            <td align="left" height="85" valign="bottom" style="font-size: 12px; font-family: verdana;">Signature of the authorized Official with Branch Seal</td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;"><strong>For the Fee receiving Branch of SBI</strong>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;">1. Branch should collect
                                                    <asp:Label ID="lblBankCharges1Tab3" runat="server"></asp:Label>
                                                    extra (total of
                                                    <asp:Label ID="lblApplicationFeesTab3" runat="server"></asp:Label>
                                                    +
                                                    <asp:Label ID="lblBankCharges2Tab3" runat="server"></asp:Label>=<asp:Label ID="lblTotalPayableTab3" runat="server"></asp:Label>) from the remitter as bank charges and to be credited to the branch commission account, in accordance with CGM, Mumbai sanction Ref. No. SME/1/1071 dt. 15.03.2014
                                                </td>
                                            </tr>
                                            
                                            <tr>
                                                <td align="left" valign="middle" style="font-size: 12px; font-family: verdana;">2. Branch should write the Branch Name, Branch Code, Journal No. & Date of remittance invariably and hand over both the MDL’s copy & Candidate’s copy to the remitter duly signed.
                                                    <br />
                                                    Last Date of Remitting Processing Fee is
                                                    <asp:Label ID="lbl_Last_date_applyTab3" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
