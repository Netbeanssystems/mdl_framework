<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/notificationMaster.master" AutoEventWireup="true" CodeFile="mdljobportal_payresponse.aspx.cs" Inherits="MDLJobPortal_mdljobportal_payresponse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-content">
        <div id="main-content-inner">
            <br />
            <br />
            <div style="float: right;">
                <a onclick="return CallPrint('printDiv');" style="cursor: pointer;">
                    <img src="images/1.png" alt="Print" height="40" align="absmiddle" />Print Receipt</a>
            </div>
            <br />
            <div id="printDiv" align="center">
                <table width="830" border="1" align="center" cellpadding="5" cellspacing="0" bordercolor="#999999"
                    style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                    <tr>
                        <td colspan="2" align="center" valign="middle" style="font-family: Verdana, Geneva, sans-serif; font-size: 17px;">
                            <strong>Mazagon Dock Shipbuilders Limited.<br />
                                Dockyard Road, Mumbai - 400010</strong>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div id="divTransactionDetails" runat="server">
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>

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

        history.pushState(null, null, document.URL);
        window.addEventListener('popstate', function () {
            history.pushState(null, null, document.URL);
        });
    </script>


    <style type="text/css" media="print">
        @media print {
            @page {
                size: landscape;
                margin: 0mm;
            }
        }
    </style>

    <style type="text/css">
        #main-content {
            background: none;
        }
        /*table.payment {
            color: #000000;
            border: 1px solid #ccc;
            padding: 10px;
            display: block;
            box-shadow: 0px 0px 3px #ddd;
        }

        #main-content {
            background: none;
        }

        table.payment tbody tr td {
            font-size: 14px;
            width: 2%;
        }*/
    </style>
</asp:Content>

