<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentResponse.aspx.cs" Inherits="PaymentResponse" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server" method="post">
        <div>
            <asp:Panel ID="panel_success" Visible="false" runat="server">
                <table>
                    <thead>
                        <tr colspan="2">
                            <td>Transaction Status</td>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>Order No.</td>
                            <td><asp:Label ID="suc_ord" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Amount</td>
                            <td><asp:Label ID="suc_amt" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Payment Date & Time</td>
                            <td><asp:Label ID="suc_dt" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Status</td>
                            <td><asp:Label ID="suc_sts" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Resp. enc String</td>
                            <td><asp:TextBox TextMode="MultiLine" ID="suc_enc_res" runat="server"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td>Resp. String</td>
                            <td><asp:TextBox TextMode="MultiLine" ID="suc_res" runat="server"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td>Resp. String</td>
                            <td><asp:TextBox TextMode="MultiLine" ID="DoubleVerificationLabel" runat="server"></asp:TextBox></td>
                        </tr>
                    </tbody>
                </table>
            </asp:Panel>

            <asp:Panel ID="panel_fail" Visible="false" runat="server">
                <table>
                    <thead>
                        <tr colspan="2">
                            <td>Transaction Status</td>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>Order No.</td>
                            <td><asp:Label ID="fail_ord" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Amount</td>
                            <td><asp:Label ID="fail_amt" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Payment Date & Time</td>
                            <td><asp:Label ID="fail_dt" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Status</td>
                            <td><asp:Label ID="fail_sts" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Reason</td>
                            <td><asp:Label ID="fail_reson" runat="server"></asp:Label></td>
                        </tr>

                         <tr>
                            <td>Reason</td>
                            <td><asp:Label ID="DoubleVerificationLabel1" runat="server"></asp:Label></td>
                        </tr>
                    </tbody>
                </table>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
