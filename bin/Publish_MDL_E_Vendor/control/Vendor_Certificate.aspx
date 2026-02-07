<%@ Page Title="Vendor Certificate" Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master"
    AutoEventWireup="true" CodeFile="Vendor_Certificate.aspx.cs" Inherits="Publish_MDL_E_Vendor_control_Vendor_Certificate" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
  <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Vendor List :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="scp1" runat="server">
    </asp:ScriptManager>
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <div id="divDownloadPDF" runat="server" style="text-align: right;">
                    <asp:Button ID="btnDownlodPDF" runat="server" Text="Download PDF" class="button width130" Visible="false"
                        OnClick="btnDownlodPDF_Click" />
                      <a onclick="return CallPrint('divCertificate1');" style="cursor: pointer;">
                            <img src="../images/1.png" alt="Print" height="40" align="absmiddle" />Print Form</a>
                    <br />
                    <br />
                </div>
                <div id="divCertificate1">
                <div id="divCertificate" runat="server">
                    <table width="100%" border="1" cellpadding="2" cellspacing="2" style="border-collapse: collapse;">
                        <tr>
                            <td width="20%" align="center">
                                 <img src="http://www.mazagondock.in/Publish_MDL_E_Vendor/images/mdl.png" Width="90px" Height="90px" /> 
                            </td>
                            <td width="80%" align="center" style="border-collapse: collapse;">
                                <strong>Mazagon Dock Shipbuilders Limited<br />
                                    (Formerly known as Mazagon Dock Limited)<br />
                                    (A Govt of India Undertaking)<br />
                                    CIN: U35100MH1934GOI002079<br />
                                    Dockyard Road, Mazagaon, Mumbai-400010.INDIA<br />
                                    Certified ISO 9001:2008 For Shipbuilding Division</strong>
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                    <table width="100%" cellpadding="2" cellspacing="2">
                        <tr>
                            <td width="70%">
                               Mazagon Dock Shipbuilders Limited:
                            </td>
                            <td width="30%">
                                Tel Number : 022-23763057/23763253
                            </td>
                        </tr>
                        <tr>
                            <td width="70%">
                                Fax Number : 022-23738151
                            </td>
                            <td width="30%">
                                Website : www.mazdock.com
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td>
                               <%-- <asp:Image ID="imgLine" runat="server" ImageUrl="http://development.ikf.in/mdl2016/Publish_MDL_E_Vendor/images/line.png"
                                    Height="20px" Width="1000px" />--%>
                            </td>
                        </tr>
                    </table>
                    <table width="100%" cellpadding="2" cellspacing="2">
                        <tr>
                            <td width="70%">
                                Ref No :
                                <asp:Label ID="lblRefNo" runat="server"></asp:Label>
                            </td>
                            <td width="30%">
                                Date :
                                <asp:Label ID="lblDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                    <table width="100%" cellpadding="2" cellspacing="2">
                        <tr>
                            <td>
                                <br />
                                To,<br />
                                <br />
                                <asp:Label ID="lblVendorName" runat="server"></asp:Label><br />
                                <br />
                                <asp:Label ID="lblVendorAddress" runat="server"></asp:Label><br />
                                Tel No :
                                <asp:Label ID="lblVendorTelNo" runat="server"></asp:Label><br />
                                Fax No :
                                <asp:Label ID="lblVendorFaxNo" runat="server"></asp:Label><br />
                                Email :
                                <asp:Label ID="lblVendorEmailID" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                    <table width="100%" cellpadding="2" cellspacing="2">
                        <tr>
                            <td>
                                Dear sir,<br />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Sub :- Supplier Registration<br />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                1. Please refer to your application for Registration with M/s Mazagon Dock Shipbuilders
                                Limited.<br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                2. We are pleased to inform you that on the basis of documents/information furnished
                                by you in the application form, It has been decided to register your firm as an
                                approved Supplier with effect from date of issue of this letter for the Material
                                groups indicated below up to the <asp:Label ID="lbl_vendor_exp_date" runat="server"></asp:Label> .<br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Literal ID="litMaterialGroup" runat="server"></asp:Literal>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                                3. You may approach us at least 90days prior to expiry of the registration for renewal.
                                Form for renewal of registration may be downloaded from MDL website www.mazdock.com
                                . Please note that it shall be your responsibility to obtain /initiate formalities
                                for revalidation of the registration.<br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                4. The Registration Number allotted to you is <asp:Label ID="lbl_vendor_code" runat="server"></asp:Label>. This number should be quoted
                                on all future correspondence with MDL.<br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                5. You may keep visiting our website www.mazdock.com for quoting against our web
                                tender.<br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                6. You are required to intimate to us changes, if any, in postal address, in the
                                constitution of working of your firm, machinery, during the currency of registration,
                                along with supporting documents for change of address.<br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                7. The registration is subject to review on the basis of evaluation of your performance
                                against orders placed on you. Kindly note that deletion of Supplier's name from
                                the list of registered suppliers may be ordered by competent authority without any
                                liability - financial / or otherwise on our part, in the event of occurrence of
                                any of the following:<br />
                                <br />
                                a) If a firm fails to adhere to any /all terms and conditions of Tender enquiry
                                <br />
                                b) If a firm fails to execute a contract or fails to execute it satisfactorily against
                                the specifications/drawing.
                                <br />
                                c) If a firm is declared bankrupt or insolvent or its financial position has become
                                unsound, and in case of Limited Company, it is wound up or taken into liquidation.
                                <br />
                                d) If a firm no longer has the technical staff or equipment considered necessary.
                                <br />
                                e) If the composite Supplier rating falls below 60%.
                                <br />
                                f) Rejection cases where the firm is at fault in supplying substandard material
                                and fails to replace the rejected material within reasonable period.
                                <br />
                                g) Failure to quote in response to invitation to tender on three successive occasions.
                                <br />
                                h) Rendering of false information or concealing factual information in the application
                                for registration or quotation.
                                <br />
                                i) Banned or De-barred by other Government agencies.
                                <br />
                                j) Any other grounds which in the opinion of competent authority; render retention
                                <br />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                8. The registration shall not bind Mazagon Dock Shipbuilders Limited to give you
                                any priority or preference in placement of purchase orders or assured business.<br />
                                <br />
                            </td>
                        </tr>
                    </table>
                    <table width="100%" cellpadding="2" cellspacing="2">
                        <tr>
                            <td>
                                Thanking you,
                            </td>
                        </tr>
                        <tr align="right">
                            <td>
                                Yours faithfully,<br />
                                For Mazagon Dock Shipbuilders limited
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr align="right">
                            <td>
                                GM(MATERIAL)
                            </td>
                        </tr>
                    </table>
                </div>
                    </div>
            </div>
        </div>
    </div>


</asp:Content>
