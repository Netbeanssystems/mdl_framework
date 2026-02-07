<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Inquire.aspx.cs" Inherits="Inquire" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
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

                <td colspan="4" class="auto-style1"></td>

            </tr>
        </table>
        <br />
        <asp:Button ID="submit" Text="submit" Width="100px" runat="server" OnClick="Button1_Click" ValidationGroup="A" />
        <div id="Literal1" runat="server">
        </div>
    </form>
</body>
</html>
