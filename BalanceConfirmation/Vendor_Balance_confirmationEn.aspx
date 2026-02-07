<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/User.master" AutoEventWireup="true" CodeFile="Vendor_Balance_confirmationEn.aspx.cs" Inherits="BalanceConfirmation_Vendor_Balance_confirmationEn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <br />
        <br />
    </div>
    <div style="margin-left: 87%;">
        <a id="btnViewForm" href="javascript:void(0)" onclick="return CallPrint('divprint')">
            <img src="images/1.png" alt="Print" height="40" align="middle" /></a>
    </div>
    <div style="width: 80%; margin-left: 10%;" id="divprint">
        <div class="printWrap">
            <table style="border: 1px solid #000; width: 100%; overflow: hidden;" cellspacing="0" cellspacing="0">
                <tr>
                    <td width="720" valign="top" align="center">
                        <p>
                            <b><span>
                               <img width="550" height="100" src="../images/logo-english.jpg"/></span></b>
                        </p>
                    </td>
                </tr>
            </table>
            <%--   <hr style="border: 1px solid; height: 1px;" />--%>
            <table style="border: 1px solid #000; width: 100%; overflow: hidden;" cellspacing="0" cellspacing="0">
                <tr>
                    <td width="720" valign="center">
                        <p><b><span>To, Vendor Code- <asp:Label ID="lbl_Vendor_Code" runat="server"></asp:Label> </span>  <span style="float:right;margin-right:10px"> <strong><asp:Label ID="lbl_RUNDATE" runat="server"></asp:Label></strong></span></b></p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine1" runat="server"></asp:Label>
                            </span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine2" runat="server"></asp:Label></span>
                        </p>
                    </td>
                </tr>
                <tr id="tr_address3" runat="server">
                    <td width="720" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine3" runat="server"></asp:Label></span>
                        </p>
                    </td>
                </tr>
                <tr id="tr_address4" runat="server">
                    <td width="720" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine4" runat="server"></asp:Label></span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center">
                        <p>
                            <span>Vendor Code-
                                <asp:Label ID="lbl_Vendor_Code1" runat="server"></asp:Label></span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center">
                        <p></p>
                    </td>
                </tr>
            </table>
            <div id="div_TemplateBody" runat="server"></div>
            <p align="center">
                <img src="images/Horizontalcut.JPG" />
            </p>
            <table style="border: 1px solid #000; width: 100%; overflow: hidden;" cellspacing="0" cellspacing="0">
                <tr>
                    <td width="720" valign="center" colspan="2">
                        <p class="MsoNormal" align="center"></p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center" colspan="2">
                        <p class="MsoNormal" align="center"><b><span>PART B</span></b></p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center" colspan="2"></td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p><b><span>To,</span></b></p>
                    </td>
                    <td width="360" valign="center">
                        <p><b><span>From,</span></b></p>
                    </td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lbl_CompanyName" runat="server"></asp:Label></span>
                        </p>
                    </td>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine11" runat="server"></asp:Label></span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lbl_Designation" runat="server"></asp:Label></span>
                        </p>
                    </td>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine22" runat="server"></asp:Label></span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblCompany_AddressLine1" runat="server"></asp:Label></span>
                        </p>
                    </td>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine33" runat="server"></asp:Label>
                            </span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblCompany_AddressLine2" runat="server"></asp:Label></span>
                        </p>
                    </td>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblAddressLine44" runat="server"></asp:Label></span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p>
                            <span>
                                <asp:Label ID="lblCompany_AddressLine3" runat="server"></asp:Label></span>
                        </p>
                        <p>
                            <span>
                                <asp:Label ID="lblCompany_AddressLine4" runat="server"></asp:Label></span>
                        </p>
                    </td>
                    <td width="360" valign="center">
                        <p  id="P_vendor_Code" runat="server">
                            <span>Vendor Code-
                                <asp:Label ID="lbl_Vendor_Code2" runat="server"></asp:Label></span>
                        </p>

                    </td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p><span>Email ID :<asp:Label ID="lbl_Email_ID" runat="server"></asp:Label></span></p>
                    </td>
                    <td width="360" valign="center">
                        <p></p>
                    </td>
                </tr>
                <tr>
                    <td width="360" valign="center">
                        <p></p>
                    </td>
                    <td width="360" valign="center">
                        <p></p>
                    </td>
                </tr>
            </table>
            <table style="border: 1px solid #000; margin-bottom: 15px; width: 100%; overflow: hidden;" cellspacing="0" cellspacing="0">
                <tr>
                    <td width="720" valign="center" colspan="2">
                        <p><span>Dear Sir,</span></p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center" colspan="2">
                        <p>
                            <span>We confirm that the above stated amount of INR
                                <asp:Label ID="lbl_Balance_Amount1" runat="server"></asp:Label>
                                due to/from M/s. Mazagon Dock Shipbuilders Limited as on </span><span>
                                    <asp:Label ID="lbl_As_On_Date1" runat="server"></asp:Label>
                                </span><span>(dd/mm/yyyy) is correct.</span>
                        </p>
                    </td>
                </tr>
                <tr>
                    <td width="720" valign="center" colspan="2" colspan="2">
                        <p><span>Date:</span></p>
                        <p></p>
                    </td>
                </tr>
                <tr>
                    <td>
                        <p><span>Place:</span></p>
                    </td>
                    <td>
                        <p class="MsoNormal" align="right" style="margin-bottom: 0.0000pt; text-align: right;"><span>Signature with Rubber Stamp</span></p>
                    </td>
                </tr>

            </table>

        </div>
    </div>
    <style>
        #main-content {
            background: none;
            background-size: cover;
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
</asp:Content>

