<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>FonePaisa - Payment Page</title>
    <meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1" />
</head>
<body>
    <form id="frmTransaction" name="frmTransaction" runat="server">
        <div id="frmError" runat="server">
            <span style="color: red">Please fill all mandatory fields.</span>
            <br />
            <br />
        </div>
        <table>
            <tr>
                <td><b>Mandatory Parameters</b></td>
            </tr>
            <tr>
                <td>Invoice No</td>
                <td>
                    <asp:TextBox ID="txtInvoiceNo" runat="server" /><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="txtInvoiceNo" Display="Dynamic" Font-Bold="True" ForeColor="#CC3300" SetFocusOnError="True" ValidationGroup="A"></asp:RequiredFieldValidator></td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>Amount: </td>
                <td>
                    <asp:TextBox ID="amount" runat="server" /><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="amount" Display="Dynamic" ForeColor="#FF3300" ValidationGroup="A"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="Value you entered is Invalid" ControlToValidate="amount" Display="Dynamic" ForeColor="#FF3300" MaximumValue="10000" MinimumValue="1" SetFocusOnError="True" Type="Double" ValidationGroup="A"></asp:RangeValidator></td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td><b>Optional Parameters</b></td>
            </tr>
            <tr>
                <td>Email: </td>
                <td>
                    <asp:TextBox ID="email" runat="server" /></td>
                <td>Note: </td>
                <td>
                    <asp:TextBox ID="txtNote" runat="server" /></td>

            </tr>
            <tr>
                <td>Mobile No: </td>
                <td>
                    <asp:TextBox ID="phone" runat="server" /></td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>

                <td colspan="4" class="auto-style1"></td>

            </tr>
        </table>
        <br />
        <asp:Button ID="submit" Text="submit" Width="100px" runat="server" OnClick="Button1_Click" ValidationGroup="A" />
    </form>
</body>
</html>
