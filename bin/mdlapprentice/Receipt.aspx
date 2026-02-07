<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/User.master" AutoEventWireup="true" CodeFile="Receipt.aspx.cs" Inherits="MDLApprentice_Receipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function PrintDiv() {
            var divToPrint = document.getElementById('divToPrint');
            var popupWin = window.open('', '', 'left=100,top=50,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            popupWin.document.open();
            popupWin.document.write('<html><body onload="window.print()">' + divToPrint.innerHTML + '');
            popupWin.document.close();
        }
    </script>
    <style type="text/css">
        .tblpayment {
            width: 80%;
            border-collapse: collapse;
            margin: 0 auto;
            border: 1px solid #333;
        }

        .button {
            display: inline-block;
            padding: 7px 20px;
            color: #fff;
            text-decoration: none;
            cursor: pointer;
            border: 1px solid #35528e;
            border-radius: 4px;
            background: #6c97f3;
            background: -moz-linear-gradient(top, #6c97f3 0%, #4d70b9 46%, #35528e 100%);
            background: -webkit-linear-gradient(top, #6c97f3 0%,#4d70b9 46%,#35528e 100%);
            background: linear-gradient(to bottom, #6c97f3 0%,#4d70b9 46%,#35528e 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#6c97f3', endColorstr='#35528e',GradientType=0 );
            margin-right: 70px;
        }

        @media print {
            #tblPaymentReceipt {
                width: 100%;
            }
        }
    </style>
    <div>
        <div>
            <br />
            <strong>
                <asp:Label ID="lblMsg" runat="server" Visible="false"></asp:Label></strong>
            <br />
            <br />
        </div>
        <div align="right" style="padding-right: 60px;">
            <asp:Button ID="btnPrint" runat="server" Text="Print" OnClientClick="PrintDiv();" CssClass="button" />
            <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="button" />
            <br />
            <br />
        </div>
        <div id="divToPrint">
            <table id="tblPaymentReceipt" runat="server" cellpadding="7" border="2" rules="cols"
                frame="box" class="tblpayment">
                <tr>
                    <td colspan="2">
                        <asp:Image ID="img_MDLlogo" runat="server" ImageUrl="http://mazagondock.in/images/logo-english.jpg"
                            AlternateText="MDL Logo" Height="100px" Width="380px" />
                    </td>
                </tr>
                <tr>
                    <td width="20%">
                        <strong>Job Name :</strong>
                    </td>
                    <td width="60%">
                        <asp:HiddenField ID="hfJobId" runat="server" />
                        <asp:HiddenField ID="hfRegId" runat="server" />
                        <asp:Label ID="lblJobName" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Job Registration Number :</strong>
                    </td>
                    <td>
                        <asp:Label ID="lblJobRegistrationNumber" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Name in Full :</strong>
                    </td>
                    <td>
                        <asp:Label ID="lblName" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Transaction Date :</strong>
                    </td>
                    <td>
                        <asp:Label ID="lblTransactionDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Amount :</strong>
                    </td>
                    <td>
                        <asp:Label ID="lblAmount" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Amount in Words :</strong>
                    </td>
                    <td>
                        <asp:Label ID="lblTotalAmtInWord" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <br />
            <br />
        </div>
    </div>
</asp:Content>

