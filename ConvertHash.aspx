<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ConvertHash.aspx.cs" Inherits="ConvertHash" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="txtSalt" Enabled="false" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtpwdhashed"  Enabled="false" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtspwdhashed" TextMode="MultiLine" Enabled="false" runat="server"></asp:TextBox>

            <br />
            <br />
            <br />
            <br />


            <asp:TextBox ID="txt_tbl" placeholder="Enter Table Name" runat="server"></asp:TextBox>
            <asp:TextBox ID="txt_col1" placeholder="Enter Column 1 - Id" runat="server"></asp:TextBox>
            <asp:TextBox ID="txt_col2" placeholder="Enter Column 2 - Pwd" runat="server"></asp:TextBox>


            <asp:Button id="btnserver" runat="server" OnClick="btnserver_Click" Text="Click to Hash" />

            <br />
            <br />
            <br />
            <br />

            <hr />

            <br />
            <br />
            <br />
            <br />

            <asp:TextBox ID="PwdToBeHash" placeholder="Enter Pass To be Hash" runat="server"></asp:TextBox>
            <asp:TextBox ID="HashShowHere" placeholder="Hashed Pass shows Here" Enabled="false" TextMode="MultiLine" runat="server"></asp:TextBox>
            <asp:Button id="btnPwdToBeHash" runat="server" OnClick="btnPwdToBeHash_Click" Text="Click to Hash" />

        </div>
    </form>
</body>
</html>
