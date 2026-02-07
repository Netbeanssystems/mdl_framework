<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="envelope.aspx.cs" Inherits="envelope" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Job Application Envelope:: Job Portal :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script type="text/javascript" src="js/jquery.tools.min.js"></script>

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
    <div>
        <%--<!--#include file="inc/header.asp" -->
        <!--#include file="inc/menu.asp" -->--%>
        <table width="830" border="0" align="center" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif;
            font-size: 12px;">
            <tr>
                <td valign="middle">
                    Print Envelope <a onclick="return CallPrint('divApplicantData');" style="cursor: pointer;">
                        <img src="images/print.png" alt="Print" height="40" align="middle" /></a>
                </td>
                <td valign="middle">
                    Print Application Form<asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"><img src="images/print.png" alt="Print" height="40" align="middle" /></asp:LinkButton>
                </td>
            </tr>
        </table>
        <div id="divApplicantData">
            <br />
            <br />
            <br />
            <table width="80%" border="0" cellspacing="0" cellpadding="5" style="margin-left: 100px;">
                <tr>
                    <td width="200" colspan="2" align="center" valign="middle">
                        <p style="font-family: Verdana; font: 20px; font-style: normal; font-weight: bold">
                            “&nbsp;Application For The Post Of
                            <asp:Label ID="lbl_postof" runat="server"></asp:Label>&nbsp; ”</p>
                    </td>
                </tr>
                <tr>
                    <td width="200" colspan="2" align="center" valign="middle">
                        <p style="font-family: Verdana; font: 20px; font-style: normal; font-weight: bold">
                            Ref. No.-
                            <asp:Label ID="lbl_ref_no" runat="server"></asp:Label></p>
                    </td>
                </tr>
                <tr>
                    <td width="200" colspan="2" align="left" valign="middle">
                        <p style="font-family: Verdana; font-size: 12px; line-height: 20px; font-style: normal; font-weight: bold">
                            <strong>To,<br />
                                ED(HR),<br />
                                Mazagon Dock Shipbuilders Limited,<br />
                                Dockyard Road,<br />
                                Mazagon, Mumbai-400010.</strong>
                    </td>
                </tr>
                <tr>
                    <td width="200" colspan="2" align="left" valign="middle" style="height: 100px;">
                    </td>
                </tr>
                <tr>
                    <td width="200" colspan="2" align="left" valign="middle">
                        <p style="font-family: Verdana; font: 20px; font-style: normal; font-weight: bold">
                            From<br />
                            <br />
                            <asp:Label ID="lbl_name" runat="server">&nbsp;</asp:Label>(<asp:Label ID="lbl_apply_no"
                                runat="server"></asp:Label>)</p>
                    </td>
                </tr>
            </table>
        </div>
        <%--#include file="inc/footer.asp" --%>
    </div>
    </form>
</body>
</html>
